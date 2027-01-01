/**
 * @param {string} num1
 * @param {string} num2
 * @param {number} minSum
 * @param {number} maxSum
 * @return {number}
 */
function countGoodIntegers(num1, num2, minSum, maxSum) {
    const MOD = 1000000007;
    // A bound can pass the largest exact Number, so the numbers are BigInts.
    const high = BigInt(num2);
    let count = 0;
    for (let number = BigInt(num1); number <= high; number++) {
        let digitSum = 0;
        for (const c of number.toString()) digitSum += c.charCodeAt(0) - 48;
        if (digitSum >= minSum && digitSum <= maxSum) count = (count + 1) % MOD;
    }
    return count;
}
