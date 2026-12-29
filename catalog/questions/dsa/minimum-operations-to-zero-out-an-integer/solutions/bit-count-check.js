/**
 * @param {number} num1
 * @param {number} num2
 * @return {number}
 */
function minOperationsToZero(num1, num2) {
    for (let count = 0; count <= 60; count++) {
        // What the powers of two must add up to.
        const rest = num1 - count * num2;
        const ones = countOnes(rest);
        if (ones <= count && count <= rest) return count;
    }
    return -1;
}

// Bitwise operators cut a number to 32 bits, so halve it with division instead.
function countOnes(value) {
    let ones = 0;
    for (let v = value; v > 0; v = Math.floor(v / 2)) ones += v % 2;
    return ones;
}
