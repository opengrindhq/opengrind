/**
 * @param {number} n
 * @param {number[][]} relations
 * @param {number[]} time
 * @return {number}
 */
function minimumTime(n, relations, time) {
    const finish = time.slice();  // finish[i] is the earliest month course i + 1 can finish, as far as known so far
    let changed = true;
    while (changed) {
        changed = false;
        for (const [before, course] of relations) {
            const candidate = finish[before - 1] + time[course - 1];
            if (candidate > finish[course - 1]) {
                finish[course - 1] = candidate;
                changed = true;
            }
        }
    }
    let latest = 0;
    for (const f of finish) latest = Math.max(latest, f);
    return latest;
}
