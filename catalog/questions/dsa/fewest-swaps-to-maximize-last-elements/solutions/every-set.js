/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minSwapsToMaximizeLast(nums1, nums2) {
    const n = nums1.length;
    let best = -1;
    // Each number below 2^n is one set of swaps: its bit i says whether index i is swapped.
    for (let chosen = 0; chosen < 2 ** n; chosen++) {
        const arr1 = nums1.slice(), arr2 = nums2.slice();
        let swaps = 0;
        for (let i = 0; i < n; i++) {
            if (Math.floor(chosen / 2 ** i) % 2 === 1) {
                [arr1[i], arr2[i]] = [arr2[i], arr1[i]];
                swaps++;
            }
        }
        const big1 = Math.max(...arr1), big2 = Math.max(...arr2);
        const works = arr1[n - 1] === big1 && arr2[n - 1] === big2;
        if (works && (best < 0 || swaps < best)) best = swaps;
    }
    return best;
}
