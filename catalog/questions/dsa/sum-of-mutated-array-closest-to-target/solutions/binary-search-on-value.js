function findBestValue(arr, target) {
    const totalAt = (value) => arr.reduce((sum, a) => sum + Math.min(a, value), 0);
    let low = 0, high = Math.max(...arr);
    while (low < high) {
        const mid = Math.floor((low + high) / 2);
        if (totalAt(mid) >= target) high = mid;
        else low = mid + 1;
    }
    if (low > 0 && Math.abs(totalAt(low - 1) - target) <= Math.abs(totalAt(low) - target)) {
        return low - 1;
    }
    return low;
}
