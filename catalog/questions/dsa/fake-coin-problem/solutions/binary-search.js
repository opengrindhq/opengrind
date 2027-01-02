function findFakeCoin(prefixSums) {
    let lo = 0, hi = prefixSums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const total = prefixSums[mid];
        if (total === mid) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
