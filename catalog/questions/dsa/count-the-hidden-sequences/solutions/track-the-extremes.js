/**
 * @param {number[]} differences
 * @param {number} lower
 * @param {number} upper
 * @return {number}
 */
function numberOfArrays(differences, lower, upper) {
    let total = 0, low = 0, high = 0;
    for (const step of differences) {
        total += step;
        low = Math.min(low, total);
        high = Math.max(high, total);
    }
    return Math.max(0, (upper - high) - (lower - low) + 1);
}
