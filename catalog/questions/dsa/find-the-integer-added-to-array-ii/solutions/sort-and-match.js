/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function minimumAddedInteger(nums1, nums2) {
    const a = [...nums1].sort((p, q) => p - q);
    const b = [...nums2].sort((p, q) => p - q);
    let best = Infinity;
    // Two deletions leave the smallest survivor at one of the first three sorted positions.
    for (let i = 0; i < 3; i++) {
        const x = b[0] - a[i];
        if (x >= best) continue;
        // Both lists are in order, so one pass matches what it can and skips the deleted values.
        let j = 0;
        for (let k = 0; k < a.length; k++) {
            const moved = a[k] + x;
            if (j < b.length && moved === b[j]) j++;
        }
        if (j === b.length) best = x;
    }
    return best;
}
