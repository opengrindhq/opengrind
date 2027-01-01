function countGp(nums, ratio) {
    const MOD = 1000000007;
    let total = 0;
    for (let j = 0; j < nums.length; j++) {
        const firsts = [];
        for (let i = 0; i < j; i++) {
            if (nums[i] * ratio === nums[j]) firsts.push(i);
        }
        const lasts = [];
        for (let k = j + 1; k < nums.length; k++) {
            if (nums[k] === nums[j] * ratio) lasts.push(k);
        }
        const before = firsts.length;
        const after = lasts.length;
        const made = before * after;
        total = (total + made) % MOD;
    }
    return total;
}
