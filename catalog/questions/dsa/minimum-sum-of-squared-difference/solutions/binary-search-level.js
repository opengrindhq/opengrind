function minSumSquareDiff(nums1, nums2, k1, k2) {
    const gaps = nums1.map((a, i) => Math.abs(a - nums2[i]));
    const moves = k1 + k2;
    // Steps needed to cut every gap down to `level`. A gap at or below it costs nothing.
    const cost = (level) => {
        let total = 0;
        for (const gap of gaps) if (gap > level) total += gap - level;
        return total;
    };
    const toZero = cost(0);
    if (toZero <= moves) return 0;
    // Find the lowest level the steps can pay for. A higher level never costs more.
    let low = 1;
    let high = gaps.reduce((largest, gap) => Math.max(largest, gap), 0);
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const need = cost(mid);
        if (need <= moves) high = mid;
        else low = mid + 1;
    }
    const level = low;
    const spent = cost(level);
    const left = moves - spent;  // always fewer than the gaps at `level`
    let atLevel = 0;
    let below = 0;  // the squares of the gaps no step touches
    for (const gap of gaps) {
        if (gap >= level) {
            atLevel++;
        } else {
            const square = gap * gap;
            below += square;
        }
    }
    // Each step left over takes one more gap from `level` to one lower.
    const lower = level - 1;
    const stay = atLevel - left;
    const total = below + stay * level * level + left * lower * lower;
    return total;
}
