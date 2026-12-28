function findBestValue(arr, target) {
    const totalAt = (value) => arr.reduce((sum, a) => sum + Math.min(a, value), 0);
    // Find the smallest value whose total reaches the target, or the largest number if none does.
    let low = 0, high = Math.max(...arr);
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        const total = totalAt(mid);
        if (total >= target) high = mid;
        else low = mid + 1;
    }
    // The value just below may be closer, or just as close, and then the smaller one wins.
    if (low > 0) {
        const below = totalAt(low - 1);
        const belowGap = Math.abs(below - target);
        const atLow = totalAt(low);
        const lowGap = Math.abs(atLow - target);
        if (belowGap <= lowGap) return low - 1;
    }
    return low;
}
