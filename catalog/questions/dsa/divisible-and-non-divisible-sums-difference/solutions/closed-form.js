/**
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function differenceOfSums(n, m) {
    const total = n * (n + 1) / 2;
    // The multiples of m up to n are m times 1, 2, ..., k.
    const k = Math.floor(n / m);
    const num2 = m * k * (k + 1) / 2;
    // total holds each multiple once as a plus. The first num2 removes it, the second makes it a minus.
    return total - 2 * num2;
}
