/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function maxUncrossedLines(nums1, nums2) {
    const n = nums1.length;
    let best = 0;
    // Each bit of mask says whether that top number is picked.
    for (let mask = 0; mask < 2 ** n; mask++) {
        const picked = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                picked.push(nums1[i]);
            }
        }
        // Only a longer choice can beat best, so a shorter one is not checked.
        if (picked.length <= best) {
            continue;
        }
        // Walk the bottom row once, joining the picked numbers in order.
        let joined = 0;
        for (const y of nums2) {
            if (joined < picked.length && picked[joined] === y) {
                joined++;
            }
        }
        if (joined === picked.length) {
            best = joined;
        }
    }
    return best;
}
