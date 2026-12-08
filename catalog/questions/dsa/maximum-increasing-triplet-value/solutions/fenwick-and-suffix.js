function maximumIncreasingTripletValue(nums) {
    const n = nums.length;
    const NEG = -Infinity;
    const values = [...new Set(nums)].sort((a, b) => a - b);
    const m = values.length;
    const rank = new Map();
    values.forEach((v, i) => rank.set(v, i + 1));
    // Fenwick tree over value ranks; a prefix query gives the largest earlier value below nums[j].
    const tree = new Array(m + 1).fill(NEG);
    const suffix = new Array(n + 1).fill(NEG);
    for (let k = n - 1; k >= 0; k--) {
        suffix[k] = Math.max(suffix[k + 1], nums[k]);
    }
    let best = NEG;
    for (let j = 0; j < n; j++) {
        const r = rank.get(nums[j]);
        let left = NEG;
        for (let p = r - 1; p > 0; p -= p & -p) {
            left = Math.max(left, tree[p]);
        }
        const right = suffix[j + 1];
        if (left !== NEG && right > nums[j]) {
            best = Math.max(best, left - nums[j] + right);
        }
        for (let p = r; p <= m; p += p & -p) {
            tree[p] = Math.max(tree[p], nums[j]);
        }
    }
    return best;
}
