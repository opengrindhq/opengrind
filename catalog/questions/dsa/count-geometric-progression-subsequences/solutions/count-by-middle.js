function countGp(nums, ratio) {
    const MOD = 1000000007;
    const left = new Map();
    const right = new Map();
    for (const x of nums) right.set(x, (right.get(x) || 0) + 1);
    let total = 0;
    for (const x of nums) {
        right.set(x, right.get(x) - 1);
        if (x % ratio === 0) {
            const before = left.get(x / ratio) || 0;
            const after = right.get(x * ratio) || 0;
            total = (total + before * after) % MOD;
        }
        left.set(x, (left.get(x) || 0) + 1);
    }
    return total;
}
