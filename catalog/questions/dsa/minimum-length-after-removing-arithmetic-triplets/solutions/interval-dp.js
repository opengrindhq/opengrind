function minRemainingLength(nums) {
    const n = nums.length;
    const rem = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(false));
    const g = Array.from({ length: n + 1 }, () => new Array(n + 1).fill(false));
    for (let l = 0; l <= n; l++) rem[l][l] = true;
    for (let len = 3; len <= n; len++) {
        for (let l = 0; l + len <= n; l++) {
            const r = l + len;
            const a = nums[l], b = nums[r - 1];
            let ok = false;
            for (let m = l + 1; m < r - 1 && !ok; m++) {
                ok = 2 * nums[m] === a + b && rem[l + 1][m] && rem[m + 1][r - 1];
            }
            g[l][r] = ok;
        }
        for (let l = 0; l + len <= n; l++) {
            const r = l + len;
            let ok = false;
            for (let p = l + 3; p <= r && !ok; p++) ok = g[l][p] && rem[p][r];
            rem[l][r] = ok;
        }
    }
    const kept = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        kept[i] = kept[i - 1] + 1;
        for (let j = 0; j < i; j++) {
            if (rem[j][i]) kept[i] = Math.min(kept[i], kept[j]);
        }
    }
    return kept[n];
}
