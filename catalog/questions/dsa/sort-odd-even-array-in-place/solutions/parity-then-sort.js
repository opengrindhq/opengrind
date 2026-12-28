function sortOddEven(nums) {
    let oddEnd = 0;
    for (let i = 0; i < nums.length; i++) {
        const num = nums[i];
        if (num % 2 === 1) {
            [nums[oddEnd], nums[i]] = [nums[i], nums[oddEnd]];
            oddEnd++;
        }
    }
    const odds = nums.slice(0, oddEnd).sort((a, b) => b - a);
    const evens = nums.slice(oddEnd).sort((a, b) => a - b);
    odds.concat(evens).forEach((v, i) => { nums[i] = v; });
}
