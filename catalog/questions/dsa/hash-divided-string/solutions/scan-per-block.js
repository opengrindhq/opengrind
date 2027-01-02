/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function stringHash(s, k) {
    const result = [];
    for (let block = 0; block < Math.floor(s.length / k); block++) {
        let total = 0;
        for (let i = 0; i < s.length; i++) {
            if (Math.floor(i / k) === block) {
                const value = s.charCodeAt(i) - 97;
                total += value;
            }
        }
        const rest = total % 26;
        const letter = String.fromCharCode(97 + rest);
        result.push(letter);
    }
    return result.join("");
}
