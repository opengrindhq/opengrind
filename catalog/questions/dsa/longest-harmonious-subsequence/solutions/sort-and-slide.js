/**
 * @param {number[]} nums
 * @return {number}
 */
function findLHS(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    let best = 0;
    let left = 0;
    for (let right = 0; right < ordered.length; right++) {
        const high = ordered[right];
        while (high - ordered[left] > 1) {
            left++;
        }
        const low = ordered[left];
        const spread = high - low;
        const length = right - left + 1;
        if (spread === 1) {
            best = Math.max(best, length);
        }
    }
    return best;
}
