/**
 * @param {number[]} hours
 * @return {number}
 */
function countCompleteDayPairs(hours) {
    const counts = new Array(24).fill(0);  // counts[r]: earlier tasks that are r hours past a whole day
    let pairs = 0;
    for (const length of hours) {
        const leftover = length % 24;
        const partner = (24 - leftover) % 24;  // the last % 24 turns 24 into 0
        const found = counts[partner];
        pairs += found;
        counts[leftover]++;  // after the lookup, so a task never pairs with itself
    }
    return pairs;
}
