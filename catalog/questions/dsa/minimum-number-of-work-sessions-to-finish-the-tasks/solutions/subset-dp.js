/**
 * @param {number[]} tasks
 * @param {number} sessionTime
 * @return {number}
 */
function minSessions(tasks, sessionTime) {
    const n = tasks.length;
    const full = (1 << n) - 1;
    // best[mask] = [sessions used, hours in the latest one] for the tasks in mask; fewer sessions first.
    const best = new Array(1 << n).fill(null);
    best[0] = [1, 0];
    for (let mask = 0; mask <= full; mask++) {
        if (best[mask] === null) continue;
        const [sessions, used] = best[mask];
        for (let j = 0; j < n; j++) {
            if ((mask >> j) & 1) continue;
            const next = used + tasks[j] <= sessionTime ? [sessions, used + tasks[j]] : [sessions + 1, tasks[j]];
            const target = mask | (1 << j);
            const cur = best[target];
            if (cur === null || next[0] < cur[0] || (next[0] === cur[0] && next[1] < cur[1])) {
                best[target] = next;
            }
        }
    }
    return best[full][0];
}
