function waysToMakeFair(nums) {
    let count = 0;
    for (let skip = 0; skip < nums.length; skip++) {
        const rest = nums.slice(0, skip).concat(nums.slice(skip + 1));
        let evenSum = 0;
        let oddSum = 0;
        for (let j = 0; j < rest.length; j++) {
            if (j % 2 === 0) evenSum += rest[j];
            else oddSum += rest[j];
        }
        if (evenSum === oddSum) count++;
    }
    return count;
}
