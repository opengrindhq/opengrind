/**
 * @param {number[]} nums
 * @param {number[]} freq
 * @return {number[]}
 */
function mostFrequentIDs(nums, freq) {
    const size = 1 << 17; // IDs go up to 10^5, so 2^17 boxes are enough
    // best[size + id] is that ID's count; every other place holds the larger of the two it joins
    const best = new Array(2 * size).fill(0);
    const count = new Array(size).fill(0);
    const answer = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i], f = freq[i];
        count[x] += f;
        const copies = count[x];
        let node = size + x;
        best[node] = copies;
        for (node >>= 1; node >= 1; node >>= 1) {
            best[node] = Math.max(best[2 * node], best[2 * node + 1]);
        }
        const top = best[1];
        answer.push(top);
    }
    return answer;
}
