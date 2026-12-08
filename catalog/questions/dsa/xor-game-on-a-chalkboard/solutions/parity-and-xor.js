function xorGame(nums) {
    let total = 0;
    for (const x of nums) total ^= x;
    return total === 0 || nums.length % 2 === 0;
}
