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
            for (let k = i; k < j; k++) {
                const leftSum = prefix[k + 1] - prefix[i];
                const rightSum = prefix[j + 1] - prefix[k + 1];
                if (can[i][k] && can[k + 1][j] && leftSum === rightSum) {
                    can[i][j] = true;
                    break;
                }
            }
        }
    }
    const best = new Array(n + 1).fill(Infinity);
    best[0] = 0;
    for (let end = 1; end <= n; end++) {
        for (let start = 0; start < end; start++) {
            if (can[start][end - 1] && best[start] + 1 < best[end]) {
                best[end] = best[start] + 1;
            }
        }
    }
    return best[n];
}
