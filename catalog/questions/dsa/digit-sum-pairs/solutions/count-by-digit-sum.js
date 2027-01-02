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
    const seen = new Map();
    let pairs = 0;
    for (const number of nums) {
        const digitSum = addDigits(number);
        const before = seen.get(digitSum) || 0;
        pairs += before;
        seen.set(digitSum, before + 1);
    }
    return pairs > 0 ? pairs : -1;
}
