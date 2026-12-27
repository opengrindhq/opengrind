/**
 * @param {number[]} stoneValue
 * @return {number}
 */
function stoneGameV(stoneValue) {
    const n = stoneValue.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
    // best[l][r]: the most Alice can still score when stones l to r are left.
    // The worth of a run is its total plus its best: what Alice gains by keeping it.
    const best = Array.from({ length: n }, () => new Array(n).fill(0));
    // leftTop[l][r]: the largest worth of a run that starts at l and ends at r or before.
    const leftTop = Array.from({ length: n }, () => new Array(n).fill(0));
    // rightTop[r][l]: the largest worth of a run that ends at r and starts at l or after.
    const rightTop = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) {
        leftTop[i][i] = stoneValue[i];
        rightTop[i][i] = stoneValue[i];
    }
    for (let length = 2; length <= n; length++) {
        for (let l = 0; l + length - 1 < n; l++) {
            const r = l + length - 1;
            const total = prefix[r + 1] - prefix[l];
            // Cuts before split leave a lighter left part, and from split on it is at least half.
            let lo = l, hi = r - 1;
            while (lo < hi) {
                const mid = Math.floor((lo + hi) / 2);
                if (2 * (prefix[mid + 1] - prefix[l]) >= total) {
                    hi = mid;
                } else {
                    lo = mid + 1;
                }
            }
            let split = lo;
            if (2 * (prefix[split + 1] - prefix[l]) < total) split = r;
            // A worth is at least 1, so 0 means there is no such cut.
            const keepLeft = split > l ? leftTop[l][split - 1] : 0;
            let tie = 0;
            let firstHeavier = split;
            if (split < r && 2 * (prefix[split + 1] - prefix[l]) === total) {
                const half = prefix[split + 1] - prefix[l];
                tie = half + Math.max(best[l][split], best[split + 1][r]);
                firstHeavier = split + 1;
            }
            const keepRight = firstHeavier < r ? rightTop[r][firstHeavier + 1] : 0;
            const most = Math.max(keepLeft, tie, keepRight);
            best[l][r] = most;
            const worth = total + most;
            leftTop[l][r] = Math.max(leftTop[l][r - 1], worth);
            rightTop[r][l] = Math.max(rightTop[r][l + 1], worth);
        }
    }
    return best[0][n - 1];
}
