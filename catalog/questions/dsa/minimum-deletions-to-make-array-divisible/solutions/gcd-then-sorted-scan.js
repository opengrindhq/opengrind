/**
 * @param {number[]} nums
 * @param {number[]} numsDivide
 * @return {number}
 */
function minOperations(nums, numsDivide) {
    // A value divides every number in numsDivide exactly when it divides their greatest common divisor.
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let divisor = 0;
    for (const value of numsDivide) divisor = gcd(divisor, value);
    const sorted = [...nums].sort((a, b) => a - b);
    let deleted = 0;
    for (const value of sorted) {
        if (divisor % value === 0) return deleted;
        deleted++;
    }
    return -1;
}
