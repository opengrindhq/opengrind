function sortEvenOdd(nums) {
    const evens = nums.filter((_, i) => i % 2 === 0).sort((a, b) => a - b);
    const odds = nums.filter((_, i) => i % 2 === 1).sort((a, b) => b - a);
    return nums.map((_, i) => (i % 2 === 0 ? evens[i / 2] : odds[(i - 1) / 2]));
}
