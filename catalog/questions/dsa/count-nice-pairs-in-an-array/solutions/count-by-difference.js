function countNicePairs(nums) {
    const MOD = 1000000007;
    // Only positions with equal keys, nums[i] - rev(nums[i]), pair up.
    const keys = [];
    for (const x of nums) {
        // Read the digits from the back, so leading zeros never appear.
        let reversedX = 0, rest = x;
        while (rest > 0) {
            reversedX = reversedX * 10 + (rest % 10);
            rest = Math.floor(rest / 10);
        }
        const key = x - reversedX;
        keys.push(key);
    }

    const counts = new Map();
    for (const key of keys) counts.set(key, (counts.get(key) || 0) + 1);
    let total = 0;
    for (const size of counts.values()) {
        const pairs = size * (size - 1) / 2;
        total = (total + pairs) % MOD;
    }
    return total;
}
