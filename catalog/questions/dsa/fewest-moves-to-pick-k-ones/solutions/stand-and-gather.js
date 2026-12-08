/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} maxChanges
 * @return {number}
 */
function minMoves(nums, k, maxChanges) {
    const n = nums.length;
    const ones = [];
    const zeros = [];
    for (let i = 0; i < n; i++) (nums[i] === 1 ? ones : zeros).push(i);
    const q = ones.length;
    const prefix = [0];
    for (const p of ones) prefix.push(prefix[prefix.length - 1] + p);

    const lowerBound = (arr, x) => {
        let lo = 0, hi = arr.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (arr[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    const upperBound = (arr, x) => {
        let lo = 0, hi = arr.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (arr[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    const nearestSum = (a, s, t) => {
        let lo = Math.max(0, t - (q - s)), hi = Math.min(t, s);
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (a - ones[s - mid - 1] >= ones[s + t - mid - 1] - a) hi = mid;
            else lo = mid + 1;
        }
        const left = lo, right = t - left;
        return a * left - (prefix[s] - prefix[s - left]) + (prefix[s + right] - prefix[s]) - a * right;
    };
    const solve = (a, s, c, jlo, jhi) => {
        if (jlo > jhi) return Infinity;
        const cnt = upperBound(ones, a + c) - lowerBound(ones, a - c);
        const t = Math.min(Math.max(cnt, jlo), jhi);
        return nearestSum(a, s, t) + (k - t) * c;
    };

    let best = Infinity;
    for (let a = 0; a < n; a++) {
        const s = lowerBound(ones, a);
        const isOne = s < q && ones[s] === a;
        const r = upperBound(ones, a);
        let dn = Infinity;
        if (s > 0) dn = a - ones[s - 1];
        if (r < q) dn = Math.min(dn, ones[r] - a);
        const z = lowerBound(zeros, a);
        let dz = Infinity;
        if (z > 0) dz = a - zeros[z - 1];
        const z2 = upperBound(zeros, a);
        if (z2 < zeros.length) dz = Math.min(dz, zeros[z2] - a);
        if (q >= k) best = Math.min(best, nearestSum(a, s, k));
        if (dz < Infinity) best = Math.min(best, solve(a, s, 1 + dz, Math.max(0, k - maxChanges), Math.min(k, q)));
        if (dn < dz) best = Math.min(best, solve(a, s, 1 + dn, Math.max(isOne ? 2 : 1, k - maxChanges), Math.min(k, q)));
    }
    return best;
}
