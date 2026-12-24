function containsNearbyAlmostDuplicate(nums, indexDiff, valueDiff) {
    const width = valueDiff + 1;
    const buckets = new Map();
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        const b = Math.floor(x / width);
        if (buckets.has(b)) return true;
        const below = b - 1, above = b + 1;
        if (buckets.has(below)) {
            const keptBelow = buckets.get(below);
            const gapBelow = x - keptBelow;
            if (gapBelow <= valueDiff) return true;
        }
        if (buckets.has(above)) {
            const keptAbove = buckets.get(above);
            const gapAbove = keptAbove - x;
            if (gapAbove <= valueDiff) return true;
        }
        buckets.set(b, x);
        if (i >= indexDiff) {
            const old = nums[i - indexDiff];
            const oldBucket = Math.floor(old / width);
            buckets.delete(oldBucket);
        }
    }
    return false;
}
