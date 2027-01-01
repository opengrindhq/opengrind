/**
 * @param {number[]} start
 * @param {number[]} end
 * @return {number}
 */
function countOverlappingPairs(start, end) {
    const n = start.length;
    const starts = [...start].sort((a, b) => a - b);
    const ends = [...end].sort((a, b) => a - b);
    const total = n * (n - 1) / 2;
    let gaps = 0;
    let j = 0;
    for (const s of starts) {
        while (j < n && ends[j] < s) j++;
        gaps += j;
    }
    return total - gaps;
}
