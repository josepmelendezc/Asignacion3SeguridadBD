document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('loginForm');
    const usernameInput = document.getElementById('username');
    const passwordInput = document.getElementById('password');
    const submitBtn = document.getElementById('submitBtn');
    const btnText = document.querySelector('.btn-text');
    const loader = document.querySelector('.loader');
    const jsonOutput = document.getElementById('jsonOutput');
    const statusIndicator = document.querySelector('.status-indicator');

    form.addEventListener('submit', async (e) => {
        e.preventDefault();

        const username = usernameInput.value;
        const password = passwordInput.value;

        // UI Loading state
        btnText.classList.add('hidden');
        loader.classList.remove('hidden');
        submitBtn.disabled = true;
        statusIndicator.className = 'status-indicator loading';
        
        jsonOutput.className = 'language-json';
        jsonOutput.textContent = 'Executing query...\nConnecting to database...';

        try {
            // Send the request
            const url = `/api/login?username=${encodeURIComponent(username)}&password=${encodeURIComponent(password)}`;
            const response = await fetch(url);
            
            // Artificial delay to make it look cool/terminal-like
            await new Promise(r => setTimeout(r, 600));

            let data;
            try {
                data = await response.json();
            } catch (err) {
                data = await response.text(); // Fallback if plain text or something else
            }

            // Beautifully format the JSON output
            const formattedOutput = JSON.stringify(data, null, 4);

            if (response.ok) {
                // Success path (either logged in normally, or via Auth Bypass SQLi)
                statusIndicator.className = 'status-indicator success';
                jsonOutput.className = 'language-json success';
                jsonOutput.textContent = formattedOutput;
            } else {
                // Error path (Unauthorized, or exposed Error-based SQLi message)
                statusIndicator.className = 'status-indicator error';
                jsonOutput.className = 'language-json error';
                jsonOutput.textContent = `/* STATUS ${response.status} */\n\n` + formattedOutput;
            }
        } catch (error) {
            statusIndicator.className = 'status-indicator error';
            jsonOutput.className = 'language-json error';
            jsonOutput.textContent = `// FATAL CLIENT ERROR\n${error.message}`;
        } finally {
            // Restore UI
            btnText.classList.remove('hidden');
            loader.classList.add('hidden');
            submitBtn.disabled = false;
        }
    });

    // Add some subtle input interactions
    const inputs = document.querySelectorAll('input');
    inputs.forEach(input => {
        input.addEventListener('focus', () => {
            const label = input.closest('.input-group').querySelector('label');
            label.style.color = 'var(--accent-primary)';
        });
        
        input.addEventListener('blur', () => {
            const label = input.closest('.input-group').querySelector('label');
            label.style.color = 'var(--text-secondary)';
        });
    });
});
