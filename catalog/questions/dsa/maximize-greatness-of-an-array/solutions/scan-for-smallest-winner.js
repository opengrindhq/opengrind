/**
 * @param {number[]} nums
 * @return {number}
 */
function maximizeGreatness(nums) {
    const used = new Array(nums.length).fill(false);
    let wins = 0;
    for (const target of nums) {
        let best = -1;  // index of the smallest unused value that beats target
        for (let j = 0; j < nums.length; j++) {
            const value = nums[j];
            if (!used[j] && value > target && (best === -1 || value < nums[best])) {
                best = j;
            }
        }
        if (best !== -1) {
            used[best] = true;
            wins++;
        }
    }
    return wins;
}
