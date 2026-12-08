/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSumMinProduct(nums) {
    const MOD = 1000000007n;
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];

    const left = new Array(n);
    const right = new Array(n);
    let pending = [];
    for (let i = 0; i < n; i++) {
        while (pending.length && nums[pending[pending.length - 1]] >= nums[i]) pending.pop();
        left[i] = pending.length ? pending[pending.length - 1] + 1 : 0;
        pending.push(i);
    }

    pending = [];
    for (let i = n - 1; i >= 0; i--) {
        while (pending.length && nums[pending[pending.length - 1]] >= nums[i]) pending.pop();
        right[i] = pending.length ? pending[pending.length - 1] - 1 : n - 1;
        pending.push(i);
    }

    // Products can pass 2^53, so compare them as BigInt.
    let best = 0n;
    for (let i = 0; i < n; i++) {
        const spanSum = prefix[right[i] + 1] - prefix[left[i]];
        const product = BigInt(nums[i]) * BigInt(spanSum);
        if (product > best) best = product;
    }
    return Number(best % MOD);
}
