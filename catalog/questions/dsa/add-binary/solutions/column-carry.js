/**
 * @param {string} a
 * @param {string} b
 * @return {string}
 */
function addBinary(a, b) {
    let i = a.length - 1, j = b.length - 1, carry = 0;
    const digits = [];
    while (i >= 0 || j >= 0 || carry) {
        let total = carry;
        if (i >= 0) {
            total += Number(a[i--]);
        }
        if (j >= 0) {
            total += Number(b[j--]);
        }
        digits.push(total % 2);
        carry = Math.floor(total / 2);
    }
    return digits.reverse().join("");
}
