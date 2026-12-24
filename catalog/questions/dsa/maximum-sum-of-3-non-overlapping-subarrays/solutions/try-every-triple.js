/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function maxSumOfThreeSubarrays(nums, k) {
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
    const m = n - k + 1;
    const sums = [];
    for (let i = 0; i < m; i++) {
        const windowSum = prefix[i + k] - prefix[i];
        sums.push(windowSum);
    }

    let answer = [];
    let bestTotal = -1;
    for (let a = 0; a < m - 2 * k; a++) {
        for (let b = a + k; b < m - k; b++) {
            for (let c = b + k; c < m; c++) {
                const total = sums[a] + sums[b] + sums[c];
                if (total > bestTotal) {
                    bestTotal = total;
                    answer = [a, b, c];
                }
            }
        }
    }
    return answer;
}
