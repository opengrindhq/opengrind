function kthSmallestProduct(nums1, nums2, k) {
    const m = nums2.length;
    // How many elements of the sorted array are at most the value.
    const countLessOrEqual = (value) => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (nums2[mid] <= value) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    // How many elements of the sorted array are below the value.
    const countLessThan = (value) => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (nums2[mid] < value) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    const countAtMost = (v) => {
        let total = 0;
        for (const x of nums1) {
            if (x > 0) total += countLessOrEqual(Math.floor(v / x));
            else if (x < 0) total += m - countLessThan(-Math.floor(-v / x));
            else if (v >= 0) total += m;
        }
        return total;
    };
    let lo = -1e10, hi = 1e10;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (countAtMost(mid) >= k) hi = mid;
        else lo = mid + 1;
    }
    return lo;
}
