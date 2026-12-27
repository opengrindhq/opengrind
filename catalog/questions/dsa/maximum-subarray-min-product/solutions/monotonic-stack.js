/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSumMinProduct(nums) {
    const MOD = 1000000007n;
    const n = nums.length;
    // prefix[p]: the sum of every value before position p.
    const prefix = new Array(n + 1).fill(0);
    for (let p = 0; p < n; p++) prefix[p + 1] = prefix[p] + nums[p];

    // left[i] and right[i]: how far nums[i] stretches each way before a smaller value stops it.
    const left = new Array(n);
    const right = new Array(n);
    let stack = [];
    for (let i = 0; i < n; i++) {
        const value = nums[i];
        while (stack.length && nums[stack[stack.length - 1]] >= value) stack.pop();
        const before = stack.length ? stack[stack.length - 1] : -1;
        stack.push(i);
        const first = before + 1;
        left[i] = first;
    }

    stack = [];
    for (let i = n - 1; i >= 0; i--) {
        const value = nums[i];
        while (stack.length && nums[stack[stack.length - 1]] >= value) stack.pop();
        const after = stack.length ? stack[stack.length - 1] : n;
        stack.push(i);
        const last = after - 1;
        right[i] = last;
    }

    // Products can pass 2^53, so multiply and compare them as BigInt.
    let best = 0n;
    for (let k = 0; k < n; k++) {
        const value = nums[k];
        const start = left[k];
        const end = right[k];
        const through = prefix[end + 1];
        const earlier = prefix[start];
        const total = through - earlier;
        const product = BigInt(value) * BigInt(total);
        if (product > best) best = product;
    }
    return Number(best % MOD);
}
