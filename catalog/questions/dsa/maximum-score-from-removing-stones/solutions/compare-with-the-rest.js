/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @return {number}
 */
function maximumScore(a, b, c) {
    const total = a + b + c;
    const biggest = Math.max(a, b, c);
    return Math.min(Math.floor(total / 2), total - biggest);
}
