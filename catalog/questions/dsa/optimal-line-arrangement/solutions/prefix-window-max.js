/**
 * @param {number[]} lengths
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function maxScore(lengths, k, m) {
    const n = lengths.length;
    const q = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) q[i + 1] = q[i] + lengths[i] + 1;
    const dp = new Array(n + 1).fill(0);
    const starts = new Array(n + 1).fill(0);
    const fits = new Array(n + 1).fill(0);
    let ah = 0, at = 0, fh = 0, ft = 0;
    let lo = 0, t = -1, pushed = 0;
    for (let j = 1; j <= n; j++) {
        while (q[lo] < q[j] - 1 - k) lo++;
        const thr = q[j] - 1 - k + m;
        while (t + 1 <= j - 1 && q[t + 1] <= thr) t++;
        while (at > ah && dp[starts[at - 1]] <= dp[j - 1]) at--;
        starts[at++] = j - 1;
        const s = Math.max(lo, t + 1);
        while (at > ah && starts[ah] < s) ah++;
        let best = -Infinity;
        if (at > ah) best = dp[starts[ah]] - 1;
        while (pushed <= t) {
            while (ft > fh && dp[fits[ft - 1]] <= dp[pushed]) ft--;
            fits[ft++] = pushed;
            pushed++;
        }
        while (ft > fh && fits[fh] < lo) fh++;
        if (ft > fh) best = Math.max(best, dp[fits[fh]] + 1);
        dp[j] = best;
    }
    return dp[n];
}
