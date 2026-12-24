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
    for (let s = 0; s < m; s++) {
        const before = prefix[s];
        const through = prefix[s + k];
        const windowSum = through - before;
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
    for (let j = m - 1; j >= 0; j--) {
        if (sums[j] >= sums[best]) best = j;
        right[j] = best;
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
