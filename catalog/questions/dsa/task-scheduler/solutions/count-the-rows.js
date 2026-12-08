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
    // Letters that tie for the most jobs all need an interval in the last row.
    const tied = counts.filter((c) => c === most).length;
    return Math.max(tasks.length, (most - 1) * (n + 1) + tied);
}
