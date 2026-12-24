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

    const left = new Array(m);
    const right = new Array(m);
    let best = 0;
    for (let i = 0; i < m; i++) {
        if (sums[i] > sums[best]) best = i;
        left[i] = best;
    }
    best = m - 1;
    for (let i = m - 1; i >= 0; i--) {
        if (sums[i] >= sums[best]) best = i;
        right[i] = best;
    }

    let answer = [];
    let bestTotal = -1;
    for (let b = k; b < m - k; b++) {
        const a = left[b - k];
        const c = right[b + k];
        const total = sums[a] + sums[b] + sums[c];
        if (total > bestTotal) {
            bestTotal = total;
            answer = [a, b, c];
        }
    }
    return answer;
}
