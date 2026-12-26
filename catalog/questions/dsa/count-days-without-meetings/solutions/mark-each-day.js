/**
 * @param {number} days
 * @param {number[][]} meetings
 * @return {number}
 */
function countDays(days, meetings) {
    const covered = new Set();
    for (const [start, end] of meetings) {
        for (let day = start; day <= end; day++) {
            covered.add(day);
        }
    }
    return days - covered.size;
}
