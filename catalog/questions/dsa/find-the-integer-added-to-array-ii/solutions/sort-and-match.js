/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minimumAddedInteger(nums1, nums2) {
    const a = [...nums1].sort((p, q) => p - q);
    const b = [...nums2].sort((p, q) => p - q);
    let best = Infinity;
    for (let i = 0; i < 3; i++) {
        const x = b[0] - a[i];
        if (x >= best) continue;
        let j = 0;
        for (const v of a) {
            if (j < b.length && v + x === b[j]) j++;
        }
        if (j === b.length) best = x;
    }
    return best;
}
