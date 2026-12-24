/**
 * @param {string} secret
 * @param {string} guess
 * @return {string}
 */
function getHint(secret, guess) {
    const n = secret.length;
    let bulls = 0;
    for (let i = 0; i < n; i++) {
        if (secret[i] === guess[i]) bulls++;
    }
    const used = new Array(n).fill(false); // secret positions that already made a cow
    let cows = 0;
    for (let i = 0; i < n; i++) {
        let partner = -1; // the secret position that guess[i] pairs with
        if (secret[i] === guess[i]) continue;
        for (let j = 0; j < n && partner === -1; j++) {
            if (!used[j] && secret[j] !== guess[j] && secret[j] === guess[i]) {
                partner = j;
                used[j] = true;
                cows++;
            }
        }
    }
    return `${bulls}A${cows}B`;
}
