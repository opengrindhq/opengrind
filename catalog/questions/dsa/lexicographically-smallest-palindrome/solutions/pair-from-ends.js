/**
 * @param {string} s
 * @return {string}
 */
function makeSmallestPalindrome(s) {
    const chars = s.split("");
    let i = 0, j = chars.length - 1;
    while (i < j) {
        const smaller = chars[i] < chars[j] ? chars[i] : chars[j];
        chars[i] = smaller;
        chars[j] = smaller;
        i++;
        j--;
    }
    return chars.join("");
}
