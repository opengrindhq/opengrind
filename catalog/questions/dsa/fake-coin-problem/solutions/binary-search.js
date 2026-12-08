function findFakeCoin(prefixSums) {
    let lo = 0, hi = prefixSums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (prefixSums[mid] === mid) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
