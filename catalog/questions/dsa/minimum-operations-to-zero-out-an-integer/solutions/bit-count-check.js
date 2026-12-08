/**
 * @param {number} num1
 * @param {number} num2
 * @return {number}
 */
function minOperationsToZero(num1, num2) {
    for (let count = 0; count <= 60; count++) {
        const rest = num1 - count * num2;
        if (rest >= count && countSetBits(rest) <= count) return count;
    }
    return -1;
}

function countSetBits(value) {
    let ones = 0;
    for (let v = value; v > 0; v = Math.floor(v / 2)) ones += v % 2;
    return ones;
}
