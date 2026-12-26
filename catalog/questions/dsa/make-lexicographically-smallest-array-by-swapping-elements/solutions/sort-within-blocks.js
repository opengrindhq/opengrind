/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number[]}
 */
function lexicographicallySmallestArray(nums, limit) {
    const n = nums.length;
    const order = nums.map((_, i) => i).sort((a, b) => nums[a] - nums[b]); // positions, from smallest value to largest
    const ranked = order.map((i) => nums[i]);
    const answer = [...nums];
    let start = 0;
    for (let end = 1; end <= n; end++) {
        const last = ranked[end - 1]; // the largest value in the block so far
        const gap = end < n ? ranked[end] - last : limit + 1; // nothing left: the block must end
        if (gap > limit) {
            const positions = order.slice(start, end).sort((a, b) => a - b);
            const values = ranked.slice(start, end);
            positions.forEach((pos, t) => {
                const value = values[t];
                answer[pos] = value;
            });
            start = end;
        }
    }
    return answer;
}
