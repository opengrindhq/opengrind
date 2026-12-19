/**
 * @param {number[]} nums
 * @return {number}
 */
function lengthOfLis(nums) {
    const n = nums.length;
    let best = 0;
    // Each bit of mask says whether that value is kept.
    for (let mask = 1; mask < 2 ** n; mask++) {
        const picked = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(mask / 2 ** i) % 2 === 1) {
                picked.push(nums[i]);
            }
        }
        let rising = true;
        for (let k = 1; k < picked.length; k++) {
            if (picked[k - 1] >= picked[k]) {
                rising = false;
                break;
            }
        }
        if (rising) {
            best = Math.max(best, picked.length);
        }
    }
    return best;
}
