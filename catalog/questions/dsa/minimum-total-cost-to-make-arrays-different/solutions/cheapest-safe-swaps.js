/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minimumTotalCost(nums1, nums2) {
    const n = nums1.length;
    const matching = [];
    for (let i = 0; i < n; i++) {
        if (nums1[i] === nums2[i]) matching.push(i);
    }
    if (matching.length === 0) return 0;
    const counts = new Map();
    for (const i of matching) counts.set(nums1[i], (counts.get(nums1[i]) || 0) + 1);
    let common = -1, most = 0;
    for (const [value, count] of counts) {
        if (count > most) {
            most = count;
            common = value;
        }
    }
    let total = 0;
    for (const i of matching) total += i;
    let needed = 2 * most - matching.length;
    if (needed <= 0) return total;
    for (let j = 0; j < n; j++) {
        if (nums1[j] !== nums2[j] && nums1[j] !== common && nums2[j] !== common) {
            total += j;
            needed--;
            if (needed === 0) return total;
        }
    }
    return -1;
}
