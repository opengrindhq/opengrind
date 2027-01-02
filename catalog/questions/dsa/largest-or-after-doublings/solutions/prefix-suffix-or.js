function maximumOr(nums, k) {
    // Bitwise operators in JavaScript work on 32 bits, so the shifted values use BigInt.
    const n = nums.length;
    const suffix = new Array(n + 1).fill(0n);
    for (let i = n - 1; i >= 0; i--) {
        suffix[i] = suffix[i + 1] | BigInt(nums[i]);
    }
    let best = 0n;
    let prefix = 0n;
    for (let i = 0; i < n; i++) {
        const after = suffix[i + 1];
        const others = prefix | after;
        const doubled = BigInt(nums[i]) << BigInt(k);
        const candidate = others | doubled;
        if (candidate > best) {
            best = candidate;
        }
        prefix |= BigInt(nums[i]);
    }
    return Number(best);
}
