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
            const block = p + step;
            if (block <= m && tree[block] < k) {
                // All of this block comes before the one we want: skip it whole.
                p = block;
                k -= tree[block];
            }
        }
        return p + 1;
    };

    let best = Infinity;
    let stored = 0;
    for (let i = gap; i < n; i++) {
        const ready = i - gap; // this position is now far enough away to pair with i
        add(posOf.get(nums[ready]));
        stored++;
        const value = nums[i];
        const atOrBelow = countUpto(posOf.get(value));
        if (atOrBelow > 0) {
            const below = vals[kth(atOrBelow) - 1];
            const down = value - below;
            best = Math.min(best, down);
        }
        if (atOrBelow < stored) {
            const above = vals[kth(atOrBelow + 1) - 1];
            const up = above - value;
            best = Math.min(best, up);
        }
    }
    return best;
}
