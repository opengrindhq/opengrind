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
    // Any smaller first value sinks below lower, and any larger one climbs above upper.
    const lowestFirst = lower - low;
    const highestFirst = upper - high;
    const ways = highestFirst - lowestFirst + 1;
    return Math.max(0, ways);
}
