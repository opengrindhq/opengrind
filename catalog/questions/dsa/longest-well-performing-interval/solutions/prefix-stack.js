/**
 * @param {number[]} hours
 * @return {number}
 */
function longestWellPerforming(hours) {
    const n = hours.length;
    // score[i] is tiring minus restful days among the first i days.
    const score = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        score[i + 1] = score[i] + (hours[i] > 8 ? 1 : -1);
    }
    // A start is only worth keeping if its score is lower than every score before it.
    const starts = [0];
    for (let i = 1; i <= n; i++) {
        if (score[i] < score[starts[starts.length - 1]]) {
            starts.push(i);
        }
    }
    let best = 0;
    // From the last end back, the first end above a start is its farthest one, so that start is done.
    for (let j = n; j >= 0; j--) {
        while (starts.length > 0 && score[j] > score[starts[starts.length - 1]]) {
            const start = starts.pop();
            const length = j - start;
            best = Math.max(best, length);
        }
    }
    return best;
}
