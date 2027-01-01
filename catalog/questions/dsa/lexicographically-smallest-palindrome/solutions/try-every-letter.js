/**
 * @param {string} s
 * @return {string}
 */
function makeSmallestPalindrome(s) {
    const letters = "abcdefghijklmnopqrstuvwxyz";
    const chars = s.split("");
    const n = chars.length;
    for (let i = 0; i < Math.floor(n / 2); i++) {
        const j = n - 1 - i;
        const left = chars[i], right = chars[j];
        const costs = [];
        for (const letter of letters) {
            costs.push((letter !== left ? 1 : 0) + (letter !== right ? 1 : 0));
        }
        const fewest = Math.min(...costs);
        const pick = costs.indexOf(fewest);
        chars[i] = letters[pick];
        chars[j] = letters[pick];
    }
    return chars.join("");
}
