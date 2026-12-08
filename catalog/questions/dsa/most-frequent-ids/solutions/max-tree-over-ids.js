/**
 * @param {number[]} nums
 * @param {number[]} freq
 * @return {number[]}
 */
function mostFrequentIDs(nums, freq) {
    const size = 1 << 17;
    const best = new Array(2 * size).fill(0);
    const count = new Array(size).fill(0);
    const answer = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        count[x] += freq[i];
        let node = size + x;
        best[node] = count[x];
        for (node = node >> 1; node >= 1; node >>= 1) {
            best[node] = Math.max(best[2 * node], best[2 * node + 1]);
        }
        answer.push(best[1]);
    }
    return answer;
}
