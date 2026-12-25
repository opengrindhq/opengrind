/**
 * @param {string} s
 * @param {number} k
 * @return {boolean}
 */
function canConstruct(s, k) {
    const odd = new Array(26).fill(false);
    let oddCount = 0;
    for (const ch of s) {
        const letter = ch.charCodeAt(0) - 97;
        odd[letter] = !odd[letter];
        oddCount += odd[letter] ? 1 : -1;
    }
    const fewest = oddCount; // each palindrome has room for one letter without a partner
    const most = s.length; // each palindrome needs at least one letter
    return fewest <= k && k <= most;
}
