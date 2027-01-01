function addDigits(number) {
    let total = 0;
    let rest = number;
    while (rest > 0) {
        total += rest % 10;
        rest = Math.floor(rest / 10);
    }
    return total;
}

function countEqualDigitSumPairs(nums) {
    const sums = [];
    for (const number of nums) {
        sums.push(addDigits(number));
    }
    let pairs = 0;
    for (let i = 0; i < nums.length - 1; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            if (sums[i] === sums[j]) {
                pairs += 1;
            }
        }
    }
    return pairs > 0 ? pairs : -1;
}
