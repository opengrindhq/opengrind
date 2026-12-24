/**
 * @param {string} num1
 * @param {string} num2
 * @return {string}
 */
function addStrings(num1, num2) {
    let i = num1.length - 1, j = num2.length - 1, carry = 0;
    let result = "";
    while (i >= 0 || j >= 0 || carry) {
        let x = 0, y = 0;
        if (i >= 0) x = num1.charCodeAt(i--) - 48;
        if (j >= 0) y = num2.charCodeAt(j--) - 48;
        const total = x + y + carry;
        const digit = total % 10;
        carry = Math.floor(total / 10);
        // Adding to the front can copy the answer each time, which makes this quadratic.
        result = digit + result;
    }
    return result;
}
