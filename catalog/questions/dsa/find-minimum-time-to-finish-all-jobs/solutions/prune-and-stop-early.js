/**
 * @param {number[]} jobs
 * @param {number} k
 * @return {number}
 */
function minimumTimeRequired(jobs, k) {
    const sorted = [...jobs].sort((a, b) => b - a);
    const n = sorted.length;
    const total = sorted.reduce((a, b) => a + b, 0);
    const share = Math.ceil(total / k); // an equal share of all the work, rounded up
    const lower = Math.max(sorted[0], share); // no split can finish sooner than this
    const loads = new Array(k).fill(0);
    let best = total; // one worker doing every job

    function place(i, busiest) {
        if (busiest >= best) return;
        if (i === n) {
            best = busiest;
            return;
        }
        const tried = new Set();
        for (let w = 0; w < k; w++) {
            const load = loads[w];
            // Workers with the same total are interchangeable, so one try is enough.
            if (tried.has(load)) continue;
            tried.add(load);
            const newLoad = load + sorted[i];
            if (newLoad >= best) continue;
            loads[w] = newLoad;
            place(i + 1, Math.max(busiest, newLoad));
            loads[w] = load;
            if (best === lower) return;
        }
    }

    place(0, 0);
    return best;
}
