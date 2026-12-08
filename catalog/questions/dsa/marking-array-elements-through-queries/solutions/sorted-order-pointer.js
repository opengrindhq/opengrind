/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function unmarkedSumArray(nums, queries) {
    const n = nums.length;
    const order = Array.from({ length: n }, (_, i) => i)
        .sort((a, b) => nums[a] - nums[b] || a - b);
    const marked = new Array(n).fill(false);
    let total = nums.reduce((sum, x) => sum + x, 0);
    let pointer = 0;
    const answer = [];
    for (const [index, k] of queries) {
        if (!marked[index]) {
            marked[index] = true;
            total -= nums[index];
        }
        let taken = 0;
        while (taken < k && pointer < n) {
            const i = order[pointer++];
            if (!marked[i]) {
                marked[i] = true;
                total -= nums[i];
                taken++;
            }
        }
        answer.push(total);
    }
    return answer;
}
