/**
 * @param {number[]} nums
 * @param {number[]} freq
 * @return {number[]}
 */
function mostFrequentIDs(nums, freq) {
    const count = new Map(); // count.get(id) is how many copies of that ID there are now
    const answer = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i], f = freq[i];
        count.set(x, (count.get(x) || 0) + f);
        let largest = 0;
        for (const copies of count.values()) { // reads every count again
            largest = Math.max(largest, copies);
        }
        answer.push(largest);
    }
    return answer;
}
