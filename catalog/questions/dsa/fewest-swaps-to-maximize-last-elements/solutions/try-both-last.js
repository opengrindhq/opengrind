/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minSwapsToMaximizeLast(nums1, nums2) {
    const n = nums1.length;
    let best = -1;
    for (const swapLast of [false, true]) {
        // The final last values are fixed by this choice, and the swap at the last index costs one.
        const top1 = swapLast ? nums2[n - 1] : nums1[n - 1];
        const top2 = swapLast ? nums1[n - 1] : nums2[n - 1];
        let cost = swapLast ? 1 : 0;
        let feasible = true;
        for (let i = 0; i < n - 1; i++) {
            const keep = nums1[i] <= top1 && nums2[i] <= top2;
            const swap = nums2[i] <= top1 && nums1[i] <= top2;
            if (keep) continue;
            if (swap) {
                cost++;
            } else {
                feasible = false;
                break;
            }
        }
        if (feasible && (best < 0 || cost < best)) best = cost;
    }
    return best;
}
