/**
 * @param {number} days
 * @param {number[][]} meetings
 * @return {number}
 */
function countDays(days, meetings) {
    const ordered = [...meetings].sort((a, b) => a[0] - b[0]);
    let covered = 0;
    let blockStart = ordered[0][0], blockEnd = ordered[0][1];
    for (let i = 1; i < ordered.length; i++) {
        const [start, end] = ordered[i];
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
