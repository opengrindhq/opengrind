function countGp(nums, ratio) {
    const MOD = 1000000007;
    const left = new Map();
    const right = new Map();
    for (const x of nums) right.set(x, (right.get(x) || 0) + 1);
    let total = 0;
    for (const x of nums) {
        right.set(x, right.get(x) - 1);
        let made = 0;
        const rest = x % ratio;
        if (rest === 0) {
            const first = x / ratio;
            const last = x * ratio;
            const before = left.get(first) || 0;
            const after = right.get(last) || 0;
            made = before * after;
        }
        total = (total + made) % MOD;
        left.set(x, (left.get(x) || 0) + 1);
    }
    return total;
}
