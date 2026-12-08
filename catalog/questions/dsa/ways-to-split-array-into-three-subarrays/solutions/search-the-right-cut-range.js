/**
 * @param {number[]} nums
 * @return {number}
 */
function waysToSplit(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        prefix[i + 1] = prefix[i] + nums[i];
    }
    const total = prefix[n];
    let ways = 0;
    for (let a = 1; a < n - 1; a++) {
        // Valid middle cuts b: 2 * prefix[b] >= 2 * prefix[a] and 2 * prefix[b] <= total + prefix[a].
        const low = Math.max(a + 1, firstAtLeast(prefix, 2 * prefix[a]));
        const high = Math.min(n - 1, countAtMost(prefix, Math.floor((total + prefix[a]) / 2)) - 1);
        if (low <= high) {
            ways = (ways + high - low + 1) % MOD;
        }
    }
    return ways;
}

function firstAtLeast(values, target) {
    let lo = 0, hi = values.length;
    while (lo < hi) {
        const mid = (lo + hi) >>> 1;
        if (values[mid] >= target) {
            hi = mid;
        } else {
            lo = mid + 1;
        }
    }
    return lo;
}

function countAtMost(values, target) {
    let lo = 0, hi = values.length;
    while (lo < hi) {
        const mid = (lo + hi) >>> 1;
        if (values[mid] <= target) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return lo;
}
