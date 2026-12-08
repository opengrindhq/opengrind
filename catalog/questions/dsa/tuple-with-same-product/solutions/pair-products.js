function tupleSameProduct(nums) {
    const ways = new Map();
    for (let i = 0; i < nums.length; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const p = nums[i] * nums[j];
            ways.set(p, (ways.get(p) || 0) + 1);
        }
    }
    let total = 0;
    for (const k of ways.values()) total += 4 * k * (k - 1);
    return total;
}
