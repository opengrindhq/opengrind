/**
 * @param {number[]} start
 * @param {number[]} end
 * @return {number}
 */
function countOverlappingPairs(start, end) {
    const n = start.length;
    let count = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const laterStart = Math.max(start[i], start[j]);
            const earlierEnd = Math.min(end[i], end[j]);
            if (laterStart <= earlierEnd) count++;
        }
    }
    return count;
}
