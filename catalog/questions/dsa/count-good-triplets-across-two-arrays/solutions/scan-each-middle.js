/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function goodTriplets(nums1, nums2) {
    const n = nums1.length;
    const pos1 = new Array(n);
    const pos2 = new Array(n);
    for (let i = 0; i < n; i++) {
        pos1[nums1[i]] = i;
        pos2[nums2[i]] = i;
    }
    let total = 0;
    for (let mid = 0; mid < n; mid++) {
        const before = []; // values that come before mid in both arrays
        const after = []; // values that come after mid in both arrays
        for (let v = 0; v < n; v++) {
            if (pos1[v] < pos1[mid] && pos2[v] < pos2[mid]) before.push(v);
            else if (pos1[v] > pos1[mid] && pos2[v] > pos2[mid]) after.push(v);
        }
        const left = before.length;
        const right = after.length;
        total += left * right;
    }
    return total;
}
