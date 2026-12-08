/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number[]}
 */
function lexicographicallySmallestArray(nums, limit) {
    const order = nums.map((_, i) => i).sort((a, b) => nums[a] - nums[b]);
    const answer = [...nums];
    let start = 0;
    for (let end = 1; end <= order.length; end++) {
        if (end === order.length || nums[order[end]] - nums[order[end - 1]] > limit) {
            const positions = order.slice(start, end).sort((a, b) => a - b);
            const values = positions.map((p) => nums[p]).sort((a, b) => a - b);
            positions.forEach((p, t) => {
                answer[p] = values[t];
            });
            start = end;
        }
    }
    return answer;
}
