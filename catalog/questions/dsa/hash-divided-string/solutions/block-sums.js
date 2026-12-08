/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function stringHash(s, k) {
    let result = "";
    for (let start = 0; start < s.length; start += k) {
        let total = 0;
        for (let i = start; i < start + k; i++) {
            total += s.charCodeAt(i) - 97;
        }
        result += String.fromCharCode(97 + (total % 26));
    }
    return result;
}
