/**
 * @param {number} eventTime
 * @param {number[]} startTime
 * @param {number[]} endTime
 * @return {number}
 */
function maxFreeTime(eventTime, startTime, endTime) {
    const n = startTime.length;
    const length = [];
    for (let i = 0; i < n; i++) length.push(endTime[i] - startTime[i]);
    // free[j]: the free time before meeting j. free[n] is the free time after the last meeting.
    const free = [startTime[0]];
    for (let j = 1; j < n; j++) free.push(startTime[j] - endTime[j - 1]);
    free.push(eventTime - endTime[n - 1]);
    let best = Math.max(...free);
    const bySize = Array.from({ length: n + 1 }, (_, j) => j).sort((a, b) => free[b] - free[a]);
    for (let i = 0; i < n; i++) {
        best = Math.max(best, free[i] + free[i + 1]);
        const merged = free[i] + free[i + 1] + length[i];
        // The two largest stretches that are not beside meeting i.
        const others = [];
        for (const j of bySize) {
            if (j !== i && j !== i + 1) {
                others.push(j);
                if (others.length === 2) break;
            }
        }
        if (others.length === 0 || free[others[0]] < length[i]) continue;
        const top = free[others[0]];
        const second = others.length === 2 ? free[others[1]] : 0;
        if (second >= length[i]) {
            best = Math.max(best, merged, top);
        } else {
            best = Math.max(best, merged, second, top - length[i]);
        }
    }
    return best;
}
