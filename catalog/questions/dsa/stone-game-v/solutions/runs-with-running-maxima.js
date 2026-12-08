/**
 * @param {number[]} stoneValue
 * @return {number}
 */
function stoneGameV(stoneValue) {
    const n = stoneValue.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stoneValue[i];
    // best[l][r]: the most Alice can score from stone l to stone r.
    const best = Array.from({ length: n }, () => new Array(n).fill(0));
    // leftTop[l][k]: the largest (left sum + best[l][k2]) over cut points k2 from l to k.
    const leftTop = Array.from({ length: n }, () => new Array(n).fill(0));
    // rightTop[r][k + 1]: the largest (right sum + best[k2 + 1][r]) over cut points k2 from k to r - 1.
    const rightTop = Array.from({ length: n }, () => new Array(n + 1).fill(0));
    for (let length = 1; length <= n; length++) {
        for (let l = 0; l + length - 1 < n; l++) {
            const r = l + length - 1;
            if (length > 1) {
                const total = prefix[r + 1] - prefix[l];
                // Cut points below split leave a lighter left part; from split on it is at least half.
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
                const candidates = [];
                if (split - 1 >= l) candidates.push(leftTop[l][split - 1]);
                let firstHeavier = split;
                if (split <= r - 1 && 2 * (prefix[split + 1] - prefix[l]) === total) {
                    const leftSum = prefix[split + 1] - prefix[l];
                    const rightSum = total - leftSum;
                    candidates.push(Math.max(leftSum + best[l][split], rightSum + best[split + 1][r]));
                    firstHeavier = split + 1;
                }
                if (firstHeavier <= r - 1) candidates.push(rightTop[r][firstHeavier + 1]);
                best[l][r] = Math.max(...candidates);
            }
            const score = prefix[r + 1] - prefix[l] + best[l][r];
            leftTop[l][r] = r === l ? score : Math.max(leftTop[l][r - 1], score);
            rightTop[r][l] = Math.max(rightTop[r][l + 1], score);
        }
    }
    return best[0][n - 1];
}
