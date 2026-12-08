function minimumAverage(nums) {
    const values = [...nums].sort((a, b) => a - b);
    const n = values.length;
    let smallestSum = Infinity;
    for (let i = 0; i < n / 2; i++) {
        smallestSum = Math.min(smallestSum, values[i] + values[n - 1 - i]);
    }
    return smallestSum / 2;
}
