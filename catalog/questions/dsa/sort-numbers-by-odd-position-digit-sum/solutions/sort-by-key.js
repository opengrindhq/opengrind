function sortByOddPositionDigitSum(nums) {
    const score = n => {
        const digits = String(n);
        let sum = 0;
        for (let i = 0; i < digits.length; i += 2) {
            sum += Number(digits[i]);
        }
        return sum;
    };
    nums.sort((a, b) => score(a) - score(b) || a - b);
    return nums;
}
