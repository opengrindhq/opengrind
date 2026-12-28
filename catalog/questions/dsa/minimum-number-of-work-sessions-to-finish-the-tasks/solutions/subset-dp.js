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
    for (let mask = 0; mask < full; mask++) {
        const [sessions, used] = best[mask];
        for (let j = 0; j < n; j++) {
            if ((mask >> j) & 1) continue;
            const filled = used + tasks[j]; // the latest session if task j joins it
            const state = filled <= sessionTime ? [sessions, filled] : [sessions + 1, tasks[j]];
            const target = mask | (1 << j);
            const old = best[target];
            if (old === null || state[0] < old[0] || (state[0] === old[0] && state[1] < old[1])) {
                best[target] = state;
            }
        }
    }
    return best[full][0];
}
