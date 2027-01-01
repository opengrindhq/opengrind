function countGoodPartitions(nums) {
    const MOD = 1000000007;
    const last = new Map();
    nums.forEach((v, i) => last.set(v, i));
    let reach = -1;
    let spots = 0;
    for (let i = 0; i < nums.length; i++) {
        const end = last.get(nums[i]);
        reach = Math.max(reach, end);
        if (reach === i) spots++;
    }
    const gaps = spots - 1;  // the last spot is the end of the array, not a gap
    let result = 1;
    for (let i = 0; i < gaps; i++) result = (result * 2) % MOD;
    return result;
}
