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
    const prefixOk = [];
    const suffixOk = [];
    for (let i = 0; i < n; i++) {
        prefixOk.push(isPalindrome(0, i));
        suffixOk.push(isPalindrome(i, n - 1));
    }
    for (let center = 0; center < n; center++) {
        // The middle piece grows from the letter at center, then from the gap after it.
        for (let extra = 0; extra < 2; extra++) {
            let left = center, right = center + extra;
            while (left >= 0 && right < n && s[left] === s[right]) {
                const before = left - 1, after = right + 1;
                if (before >= 0 && after < n) {  // room for a first and a last piece
                    if (prefixOk[before] && suffixOk[after]) {
                        return true;
                    }
                }
                left = before;
                right = after;
            }
        }
    }
    return false;
}
