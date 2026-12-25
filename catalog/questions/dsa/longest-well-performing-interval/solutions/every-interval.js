/**
 * @param {number[]} hours
 * @return {number}
 */
function longestWellPerforming(hours) {
    let best = 0;
    const n = hours.length;
    for (let i = 0; i < n; i++) {
        let score = 0;
        let longest = 0; // the longest good interval with exactly i days before it
        for (let j = i; j < n; j++) {
            score += hours[j] > 8 ? 1 : -1;
            if (score > 0) {
                longest = j - i + 1;
            }
        }
        best = Math.max(best, longest);
    }
    return best;
}
