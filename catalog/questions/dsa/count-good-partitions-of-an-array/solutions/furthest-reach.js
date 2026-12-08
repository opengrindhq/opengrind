function countGoodPartitions(nums) {
    const MOD = 1000000007;
    const last = new Map();
    nums.forEach((v, i) => last.set(v, i));
    let reach = -1;
    let spots = 0;
    for (let i = 0; i < nums.length; i++) {
        reach = Math.max(reach, last.get(nums[i]));
        if (reach === i) spots++;
    }
    let result = 1;
    for (let i = 1; i < spots; i++) result = (result * 2) % MOD;
    return result;
}
