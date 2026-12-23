/**
 * @param {number} x
 * @return {boolean}
 */
function isPalindrome(x) {
    const text = String(x);
    const backwards = text.split("").reverse().join("");
    return text === backwards;
}
