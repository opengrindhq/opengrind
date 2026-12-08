/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxResult(nums, k) {
    const n = nums.length;
    const best = new Array(n);
    best[0] = nums[0];
    const candidates = [0];
    let head = 0;
    for (let i = 1; i < n; i++) {
        if (candidates[head] < i - k) head++;
        best[i] = nums[i] + best[candidates[head]];
        while (candidates.length > head && best[candidates[candidates.length - 1]] <= best[i]) {
            candidates.pop();
        }
        candidates.push(i);
    }
    return best[n - 1];
}
