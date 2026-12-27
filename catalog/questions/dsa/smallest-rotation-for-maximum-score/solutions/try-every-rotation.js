/**
 * @param {number[]} nums
 * @return {number}
 */
function bestRotation(nums) {
    let bestK = 0, bestScore = -1;
    for (let k = 0; k < nums.length; k++) {
        const rotated = nums.slice(k).concat(nums.slice(0, k));
        let score = 0;
        for (let pos = 0; pos < rotated.length; pos++) {
            const value = rotated[pos];
            if (value <= pos) score++;
        }
        // Only a higher score replaces the best, so a tie keeps the smaller rotation.
        if (score > bestScore) {
            bestK = k;
            bestScore = score;
        }
    }
    return bestK;
}
