function minimumOperations(nums) {
    let ones = 0, twos = 0, threes = 0;  // the longest kept run that ends in a 1, a 2 and a 3
    for (const x of nums) {
        if (x === 1) {
            ones += 1;
        } else if (x === 2) {
            twos = Math.max(ones, twos) + 1;
        } else {
            threes = Math.max(ones, twos, threes) + 1;
        }
    }
    return nums.length - Math.max(ones, twos, threes);
}
