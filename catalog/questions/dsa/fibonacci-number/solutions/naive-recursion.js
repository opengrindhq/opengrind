/**
 * @param {number} n
 * @return {number}
 */
function fib(n) {
    if (n < 2) return n;  // positions 0 and 1 hold 0 and 1
    const newer = fib(n - 1);
    const older = fib(n - 2);
    const total = older + newer;
    return total;
}
