function kthSmallestProduct(nums1, nums2, k) {
    const m = nums2.length;
    // How many numbers of nums2 are below the limit.
    const countBelow = (limit) => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (nums2[mid] < limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    };
    // The smallest product always comes from two numbers at the ends of their lists.
    const first = nums1[0], last = nums1[nums1.length - 1];
    let value = Math.min(first * nums2[0], first * nums2[m - 1], last * nums2[0], last * nums2[m - 1]);
    while (true) {
        let atMost = 0;
        for (const x of nums1) {
            // x * y <= value exactly when y <= value / x, rounded down
            if (x > 0) atMost += countBelow(Math.floor(value / x) + 1);
            // x * y <= value exactly when y >= value / x, rounded up
            else if (x < 0) atMost += m - countBelow(Math.ceil(value / x));
            else if (value >= 0) atMost += m;
        }
        if (atMost >= k) return value;
        value++;
    }
}
