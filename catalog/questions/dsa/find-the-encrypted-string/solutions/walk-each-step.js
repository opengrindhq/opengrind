/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function getEncryptedString(s, k) {
    const n = s.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        let spot = i;
        let letter = s[spot];
        for (let step = 1; step <= k; step++) {
            spot++;
            if (spot === n) {
                spot = 0;
            }
            letter = s[spot];
        }
        result.push(letter);
    }
    return result.join("");
}
