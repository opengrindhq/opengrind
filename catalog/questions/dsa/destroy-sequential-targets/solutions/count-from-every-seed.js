/**
 * @param {number[]} nums
 * @param {number} space
 * @return {number}
 */
function destroyTargets(nums, space) {
    let bestSeed = nums[0];
    let bestCount = 0;
    for (const seed of nums) {
        let count = 0;
        for (const v of nums) {
            // The machine only moves up, and only by whole steps.
            if (v >= seed && (v - seed) % space === 0) count++;
        }
        if (count > bestCount || (count === bestCount && seed < bestSeed)) {
            bestSeed = seed;
            bestCount = count;
        }
    }
    return bestSeed;
}
