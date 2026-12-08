function findInMountainArray(target, mountainArr) {
    const n = mountainArr.length();
    let lo = 0, hi = n - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (mountainArr.get(mid) < mountainArr.get(mid + 1)) lo = mid + 1;
        else hi = mid;
    }
    const peak = lo;
    lo = 0;
    hi = peak;
    while (lo <= hi) {
        const mid = Math.floor((lo + hi) / 2);
        const value = mountainArr.get(mid);
        if (value === target) return mid;
        if (value < target) lo = mid + 1;
        else hi = mid - 1;
    }
    lo = peak + 1;
    hi = n - 1;
    while (lo <= hi) {
        const mid = Math.floor((lo + hi) / 2);
        const value = mountainArr.get(mid);
        if (value === target) return mid;
        if (value > target) lo = mid + 1;
        else hi = mid - 1;
    }
    return -1;
}
