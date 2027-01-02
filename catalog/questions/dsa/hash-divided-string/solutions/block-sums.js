/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function stringHash(s, k) {
    const result = [];
    for (let start = 0; start < s.length; start += k) {
        let total = 0;
        for (let i = start; i < start + k; i++) {
            const value = s.charCodeAt(i) - 97;
            total += value;
        }
        const rest = total % 26;
        const letter = String.fromCharCode(97 + rest);
        result.push(letter);
    }
    return result.join("");
}
