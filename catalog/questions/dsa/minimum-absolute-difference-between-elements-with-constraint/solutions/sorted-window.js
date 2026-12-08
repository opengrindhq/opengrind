/**
 * @param {number[]} nums
 * @param {number} x
 * @return {number}
 */
function minAbsoluteDifference(nums, x) {
    const n = nums.length;
    // A position never pairs with itself, so the gap is at least 1.
    const gap = Math.max(x, 1);
    const vals = Array.from(new Set(nums)).sort((a, b) => a - b);
    const m = vals.length;
    const posOf = new Map();
    vals.forEach((v, i) => posOf.set(v, i + 1));
    // A Fenwick tree counts the stored values by their position in vals.
    const tree = new Array(m + 1).fill(0);
    let top = 1;
    while (top * 2 <= m) top *= 2;

    const add = (p) => {
        for (; p <= m; p += p & -p) tree[p]++;
    };
    const countUpto = (p) => {
        let total = 0;
        for (; p > 0; p -= p & -p) total += tree[p];
        return total;
    };
    // Position of the k-th smallest stored value.
    const kth = (k) => {
        let p = 0;
        for (let step = top; step > 0; step = Math.floor(step / 2)) {
            if (p + step <= m && tree[p + step] < k) {
                p += step;
                k -= tree[p];
            }
        }
        return p + 1;
    };

    let best = Infinity;
    let stored = 0;
    for (let i = gap; i < n; i++) {
        // nums[i - gap] is now far enough away to pair with nums[i].
        add(posOf.get(nums[i - gap]));
        stored++;
        const q = posOf.get(nums[i]);
        const atOrBelow = countUpto(q);
        if (atOrBelow > 0) best = Math.min(best, nums[i] - vals[kth(atOrBelow) - 1]);
        if (atOrBelow < stored) best = Math.min(best, vals[kth(atOrBelow + 1) - 1] - nums[i]);
    }
    return best;
}
