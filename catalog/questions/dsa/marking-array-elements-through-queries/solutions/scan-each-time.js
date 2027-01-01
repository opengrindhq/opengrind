function smallestUnmarked(nums, marked) {
    let best = -1;
    for (let i = 0; i < nums.length; i++) {
        if (!marked[i] && (best === -1 || nums[i] < nums[best])) best = i;
    }
    return best;
}

/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function unmarkedSumArray(nums, queries) {
    const marked = new Array(nums.length).fill(false);
    let total = nums.reduce((sum, x) => sum + x, 0);
    const answer = [];
    for (const [index, k] of queries) {
        if (!marked[index]) {
            marked[index] = true;
            total -= nums[index];
        }
        let taken = 0;
        while (taken < k) {
            const pick = smallestUnmarked(nums, marked);
            if (pick === -1) break;
            marked[pick] = true;
            total -= nums[pick];
            taken++;
        }
        answer.push(total);
    }
    return answer;
}
