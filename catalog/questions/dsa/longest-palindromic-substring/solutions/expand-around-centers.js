/**
 * @param {string} s
 * @return {string}
 */
function longestPalindrome(s) {
    const n = s.length;
    let bestStart = 0, bestLength = 1;
    for (let center = 0; center < n; center++) {
        for (let parity = 0; parity < 2; parity++) {
            let left = center, right = center + parity;
            while (left >= 0 && right < n && s[left] === s[right]) {
                left--;
                right++;
            }
            const length = right - left - 1;
            if (length > bestLength) {
                bestStart = left + 1;
                bestLength = length;
            }
        }
    }
    return s.slice(bestStart, bestStart + bestLength);
}
