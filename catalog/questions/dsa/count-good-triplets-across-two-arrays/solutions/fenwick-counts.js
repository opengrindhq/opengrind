/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function goodTriplets(nums1, nums2) {
    const n = nums1.length;
    const pos2 = new Array(n);
    for (let i = 0; i < n; i++) pos2[nums2[i]] = i;
    const tree = new Array(n + 1).fill(0);
    let total = 0;
    for (let i = 0; i < n; i++) {
        const p = pos2[nums1[i]];
        let left = 0;
        for (let j = p; j > 0; j -= j & -j) left += tree[j];
        const right = (n - 1 - p) - (i - left);
        total += left * right;
        for (let j = p + 1; j <= n; j += j & -j) tree[j]++;
    }
    return total;
}
