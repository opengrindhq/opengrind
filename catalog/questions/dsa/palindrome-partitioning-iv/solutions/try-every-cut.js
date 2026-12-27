/**
 * @param {string} s
 * @return {boolean}
 */
function checkPartitioning(s) {
    const n = s.length;
    const isPalindrome = (l, r) => {
        while (l < r) {
            if (s[l++] !== s[r--]) {
                return false;
            }
        }
        return true;
    };
    for (let i = 1; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            // Cut before i and before j.
            const firstOk = isPalindrome(0, i - 1);
            const middleOk = firstOk && isPalindrome(i, j - 1);
            const allOk = middleOk && isPalindrome(j, n - 1);
            if (allOk) {
                return true;
            }
        }
    }
    return false;
}
