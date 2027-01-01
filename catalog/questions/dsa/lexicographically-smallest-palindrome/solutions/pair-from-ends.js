/**
 * @param {string} s
 * @return {string}
 */
function makeSmallestPalindrome(s) {
    const chars = s.split("");
    let i = 0, j = chars.length - 1;
    while (i < j) {
        const left = chars[i], right = chars[j];
        const smaller = left < right ? left : right;
        chars[i] = smaller;
        chars[j] = smaller;
        i++;
        j--;
    }
    return chars.join("");
}
