/**
 * @param {string} secret
 * @param {string} guess
 * @return {string}
 */
function getHint(secret, guess) {
    let bulls = 0;
    const secretLeft = new Array(10).fill(0);
    const guessLeft = new Array(10).fill(0);
    for (let i = 0; i < secret.length; i++) {
        if (secret[i] === guess[i]) {
            bulls++;
        } else {
            secretLeft[Number(secret[i])]++;
            guessLeft[Number(guess[i])]++;
        }
    }
    let cows = 0;
    for (let d = 0; d < 10; d++) {
        const pairs = Math.min(secretLeft[d], guessLeft[d]); // each pair uses one d from each string
        cows += pairs;
    }
    return `${bulls}A${cows}B`;
}
