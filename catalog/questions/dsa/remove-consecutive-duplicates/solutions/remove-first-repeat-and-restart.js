/**
 * @param {string} s
 * @return {string}
 */
function removeConsecutiveDuplicates(s) {
    for (let i = 1; i < s.length; i++) {
        if (s[i] === s[i - 1]) {
            // Search the shorter string again until no repeat is left.
            return removeConsecutiveDuplicates(s.slice(0, i) + s.slice(i + 1));
        }
    }
    return s;
}
