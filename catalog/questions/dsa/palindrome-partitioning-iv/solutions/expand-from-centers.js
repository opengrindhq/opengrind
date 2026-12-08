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
        for (let extra = 0; extra < 2; extra++) {
            let left = center, right = center + extra;
            while (left >= 0 && right < n && s[left] === s[right]) {
                if (left >= 1 && prefixOk[left - 1] && right + 1 < n && suffixOk[right + 1]) {
                    return true;
                }
                left--;
                right++;
            }
        }
    }
    return false;
}
