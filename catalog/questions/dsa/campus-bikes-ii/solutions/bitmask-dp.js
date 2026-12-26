/**
 * @param {number[][]} workers
 * @param {number[][]} bikes
 * @return {number}
 */
function minTotalDistance(workers, bikes) {
    const n = workers.length, m = bikes.length;
    // best[mask] is the least total for giving the first popcount(mask) workers exactly the bikes in mask.
    // -1 marks a mask that no assignment reaches.
    const best = new Array(1 << m).fill(-1);
    best[0] = 0;
    let answer = -1;
    for (let mask = 0; mask < (1 << m); mask++) {
        if (best[mask] < 0) continue;
        let k = 0;
        for (let j = 0; j < m; j++) {
            if ((mask >> j) & 1) k++;
        }
        if (k === n) {
            if (answer < 0 || best[mask] < answer) answer = best[mask];
            continue;
        }
        const wx = workers[k][0], wy = workers[k][1];
        for (let j = 0; j < m; j++) {
            if ((mask >> j) & 1) continue;
            const distance = Math.abs(wx - bikes[j][0]) + Math.abs(wy - bikes[j][1]);
            const cost = best[mask] + distance;
            const nxt = mask | (1 << j);
            const kept = best[nxt] < 0 ? cost : Math.min(best[nxt], cost);
            best[nxt] = kept;
        }
    }
    return answer;
}
