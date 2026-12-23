/**
 * @param {string[]} tasks
 * @param {number} n
 * @return {number}
 */
function leastInterval(tasks, n) {
    const counts = new Array(26).fill(0);
    for (const t of tasks) {
        counts[t.charCodeAt(0) - 65]++;
    }
    const most = Math.max(...counts);
    // Every job of the busiest letter but its last starts a full row: the job, then n intervals of waiting.
    const rows = most - 1;
    const width = n + 1;
    // Letters that tie for the most jobs all need an interval in the last row.
    let tied = 0;
    for (const count of counts) {
        if (count === most) {
            tied++;
        }
    }
    const frame = rows * width + tied;
    // The other letters fill the waits. If they don't all fit, the rows grow and nothing is idle.
    const intervals = Math.max(tasks.length, frame);
    return intervals;
}
