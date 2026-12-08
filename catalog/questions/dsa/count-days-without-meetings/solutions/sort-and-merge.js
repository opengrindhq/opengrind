/**
 * @param {number} days
 * @param {number[][]} meetings
 * @return {number}
 */
function countDays(days, meetings) {
    const sorted = [...meetings].sort((a, b) => a[0] - b[0]);
    let covered = 0;
    let blockStart = sorted[0][0], blockEnd = sorted[0][1];
    for (let i = 1; i < sorted.length; i++) {
        const [start, end] = sorted[i];
        if (start > blockEnd) {
            covered += blockEnd - blockStart + 1;
            blockStart = start;
            blockEnd = end;
        } else {
            blockEnd = Math.max(blockEnd, end);
        }
    }
    covered += blockEnd - blockStart + 1;
    return days - covered;
}
