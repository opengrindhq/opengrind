/**
 * @param {number} n
 * @param {number} m
 * @return {number}
 */
function differenceOfSums(n, m) {
    const total = n * (n + 1) / 2;
    const k = Math.floor(n / m);
    const divisible = m * k * (k + 1) / 2;
    return total - 2 * divisible;
}
