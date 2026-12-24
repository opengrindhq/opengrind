/**
 * @param {number} n
 * @return {number}
 */
function tribonacci(n) {
    if (n === 0) return 0;
    if (n <= 2) return 1;  // terms 1 and 2 are both 1
    const third = tribonacci(n - 1);
    const second = tribonacci(n - 2);
    const first = tribonacci(n - 3);
    const total = first + second + third;
    return total;
}
