/**
 * @param {number[]} jobs
 * @param {number} k
 * @return {number}
 */
function minimumTimeRequired(jobs, k) {
    const loads = new Array(k).fill(0);
    let best = jobs.reduce((a, b) => a + b, 0);

    function place(i) {
        if (i === jobs.length) {
            best = Math.min(best, Math.max(...loads));
            return;
        }
        for (let w = 0; w < k; w++) {
            loads[w] += jobs[i];
            place(i + 1);
            loads[w] -= jobs[i];
        }
    }

    place(0);
    return best;
}
