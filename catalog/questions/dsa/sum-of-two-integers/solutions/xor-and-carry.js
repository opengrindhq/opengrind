/**
 * @param {number} a
 * @param {number} b
 * @return {number}
 */
function getSum(a, b) {
    // ^, & and << work on 32-bit integers, so a carry out of the top bit is dropped.
    while (b !== 0) {
        const total = a ^ b;
        const carry = (a & b) << 1;
        a = total;
        b = carry;
    }
    return a;
}
