function maximumOr(nums, k) {
    // Bitwise operators in JavaScript work on 32 bits, so the values that can pass 32 bits are BigInt.
    const n = nums.length;
    let best = 0n;
    for (let i = 0; i < n; i++) {
        let others = 0n;
        for (let j = 0; j < n; j++) {
            if (j !== i) {
                others |= BigInt(nums[j]);
            }
        }
        const doubled = BigInt(nums[i]) << BigInt(k);
        const candidate = others | doubled;
        if (candidate > best) {
            best = candidate;
        }
    }
    return Number(best);
}
