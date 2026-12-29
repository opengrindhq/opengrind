function minFinalLength(values) {
    const n = values.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
    const can = [];
    for (let i = 0; i < n; i++) can.push(new Array(n).fill(false));
    for (let i = 0; i < n; i++) can[i][i] = true;
    for (let len = 2; len <= n; len++) {
        for (let i = 0; i + len <= n; i++) {
            const j = i + len - 1;
            const total = prefix[j + 1] - prefix[i];
            // The values are positive, so at most one cut gives equal sums. -1 means none does.
            let cut = -1;
            for (let k = i; k < j; k++) {
                const leftSum = prefix[k + 1] - prefix[i];
                const rightSum = total - leftSum;
                if (leftSum === rightSum) {
                    cut = k;
                    break;
                }
            }
            if (cut >= 0) can[i][j] = can[i][cut] && can[cut + 1][j];
        }
    }
    const best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        for (let start = 0; start < end; start++) {
            if (can[start][end - 1]) {
                const pieces = best[start] + 1;
                best[end] = Math.min(best[end], pieces);
            }
        }
    }
    return best[n];
}
