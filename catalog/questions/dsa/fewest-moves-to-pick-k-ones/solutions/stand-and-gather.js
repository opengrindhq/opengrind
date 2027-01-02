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
        const leftSum = prefix[s] - prefix[s - left];
        const rightSum = prefix[s + right] - prefix[s];
        const leftMoves = a * left - leftSum;
        const rightMoves = rightSum - a * right;
        return leftMoves + rightMoves;
    };
    const solve = (a, b, c, jlo, jhi) => {
        if (jlo > jhi) return Infinity;
        // Take t existing ones, nearest first, and created = k - t creations that cost c each.
        const first = lowerBound(ones, a - c), end = upperBound(ones, a + c);
        const cnt = end - first;
        const t = Math.min(Math.max(cnt, jlo), jhi);
        const created = k - t;
        const slides = nearestSum(a, b, t);
        const total = slides + created * c;
        return total;
    };

    let best = Infinity;
    for (let a = 0; a < n; a++) {
        const b = lowerBound(ones, a);
        const isOne = b < q && ones[b] === a;
        const r = upperBound(ones, a);
        let dn = Infinity;
        if (b > 0) dn = a - ones[b - 1];
        if (r < q) dn = Math.min(dn, ones[r] - a);
        const z = lowerBound(zeros, a);
        let dz = Infinity;
        if (z > 0) dz = a - zeros[z - 1];
        const z2 = upperBound(zeros, a);
        if (z2 < zeros.length) dz = Math.min(dz, zeros[z2] - a);
        if (q >= k) best = Math.min(best, nearestSum(a, b, k));
        if (dz < Infinity) best = Math.min(best, solve(a, b, 1 + dz, Math.max(0, k - maxChanges), Math.min(k, q)));
        if (dn < dz) best = Math.min(best, solve(a, b, 1 + dn, Math.max(isOne ? 2 : 1, k - maxChanges), Math.min(k, q)));
    }
    return best;
}
