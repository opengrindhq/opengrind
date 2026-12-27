/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function longestEqualSubarray(nums, k) {
    const positions = new Map();
    nums.forEach((num, i) => {
        if (!positions.has(num)) positions.set(num, []);
        positions.get(num).push(i);
    });
    let best = 0;
    for (const spots of positions.values()) {
        let left = 0;
        for (let right = 0; right < spots.length; right++) {
            let kept = right - left + 1;
            let deleted = spots[right] - spots[left] + 1 - kept; // the other values in the stretch
            while (deleted > k) {
                left++;
                kept = right - left + 1;
                deleted = spots[right] - spots[left] + 1 - kept;
            }
            best = Math.max(best, kept);
        }
    }
    return best;
}
