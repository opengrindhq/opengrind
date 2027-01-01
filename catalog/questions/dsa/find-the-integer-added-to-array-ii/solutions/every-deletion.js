/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minimumAddedInteger(nums1, nums2) {
    const a = [...nums1].sort((p, q) => p - q);
    const b = [...nums2].sort((p, q) => p - q);
    let best = Infinity;
    for (let i = 0; i < a.length - 1; i++) {
        for (let j = i + 1; j < a.length; j++) {
            // Delete positions i and j. The smallest value left must land on the smallest of nums2.
            const kept = a.filter((_, k) => k !== i && k !== j);
            const x = b[0] - kept[0];
            const moved = kept.map((v) => v + x);
            if (moved.every((v, k) => v === b[k])) best = Math.min(best, x);
        }
    }
    return best;
}
