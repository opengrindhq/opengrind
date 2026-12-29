function minimumDifference(nums) {
    const n = nums.length / 3;
    let best = Infinity;
    // A cut k puts the first k values on its left and the rest on its right. Each side needs n values.
    for (let k = n; k <= 2 * n; k++) {
        const small = nums.slice(0, k).sort((a, b) => a - b).slice(0, n);
        const large = nums.slice(k).sort((a, b) => a - b).slice(-n);
        const low = small.reduce((s, x) => s + x, 0);
        const high = large.reduce((s, x) => s + x, 0);
        const gap = low - high;
        best = Math.min(best, gap);
    }
    return best;
}
