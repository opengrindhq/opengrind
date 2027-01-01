/**
 * @param {number[][]} partners
 * @param {number[][]} jobs
 * @return {number[]}
 */
function assignJobs(partners, jobs) {
    const hours = 24;
    const none = partners.length; // larger than every partner number, so any partner beats it
    // best[s][e]: the lowest-numbered partner who covers a job from s to e.
    const best = [];
    for (let s = 0; s <= hours; s++) {
        best.push(new Array(hours + 2).fill(none));
    }
    let first = hours; // the hour the earliest partner starts
    for (let i = 0; i < partners.length; i++) {
        const [start, end] = partners[i];
        if (i < best[start][end]) best[start][end] = i;
        first = Math.min(first, start);
    }
    for (let s = first; s <= hours; s++) { // nobody covers a job that starts before first
        for (let e = hours; e > s; e--) { // a job ends after it starts
            const above = s > 0 ? best[s - 1][e] : none; // covers the job that starts an hour earlier
            if (above < best[s][e]) best[s][e] = above;
            const right = best[s][e + 1]; // covers the job that ends an hour later
            if (right < best[s][e]) best[s][e] = right;
        }
    }
    const result = [];
    for (const [s, e] of jobs) {
        const found = best[s][e];
        result.push(found < none ? found : -1);
    }
    return result;
}
