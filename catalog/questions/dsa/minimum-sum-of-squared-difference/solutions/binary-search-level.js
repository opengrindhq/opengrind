function minSumSquareDiff(nums1, nums2, k1, k2) {
    const diffs = nums1.map((a, i) => Math.abs(a - nums2[i]));
    const moves = k1 + k2;
    // Moves needed to bring every gap down to `level`.
    const cost = (level) => {
        let total = 0;
        for (const d of diffs) if (d > level) total += d - level;
        return total;
    };
    if (cost(0) <= moves) return 0;
    let low = 1;
    let high = diffs.reduce((m, d) => Math.max(m, d), 0);
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (cost(mid) <= moves) high = mid;
        else low = mid + 1;
    }
    const level = low;
    const left = moves - cost(level);
    let atLevel = 0;
    let result = 0;
    for (const d of diffs) {
        if (d >= level) atLevel++;
        else result += d * d;
    }
    return result + (atLevel - left) * level * level + left * (level - 1) * (level - 1);
}
