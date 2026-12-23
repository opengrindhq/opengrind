/**
 * @param {string} a
 * @param {string} b
 * @return {string}
 */
function addBinary(a, b) {
    let i = a.length - 1, j = b.length - 1, carry = 0;
    const digits = [];
    while (i >= 0 || j >= 0 || carry) {
        let x = 0, y = 0;
        if (i >= 0) {
            x = Number(a[i--]);
        }
        if (j >= 0) {
            y = Number(b[j--]);
        }
        const total = x + y + carry;
        const digit = total % 2;
        carry = Math.floor(total / 2);
        digits.push(digit);
    }
    return digits.reverse().join("");
}
