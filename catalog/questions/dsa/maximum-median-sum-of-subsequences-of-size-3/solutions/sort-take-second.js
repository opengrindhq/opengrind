function maxMedianSum(nums) {
    const a = [...nums].sort((x, y) => x - y);
    const n = a.length;
    let total = 0;
    for (let i = 0; i < n / 3; i++) {
        total += a[n - 2 - 2 * i];
    }
    return total;
}
