function minimumOperations(nums) {
    let ones = 0, twos = 0, threes = 0;  // the longest kept list that ends in a 1, a 2 and a 3
    for (const x of nums) {
        if (x === 1) {
            const before = ones;  // the longest list this number may follow
            ones = before + 1;
        } else if (x === 2) {
            const before = Math.max(ones, twos);
            twos = before + 1;
        } else {
            const before = Math.max(ones, twos, threes);
            threes = before + 1;
        }
    }
    return nums.length - Math.max(ones, twos, threes);
}
