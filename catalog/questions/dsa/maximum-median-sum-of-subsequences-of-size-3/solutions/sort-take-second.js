function maxMedianSum(nums) {
    const ordered = [...nums].sort((x, y) => x - y);
    const n = ordered.length;
    const groups = Math.floor(n / 3);
    let total = 0;
    for (let i = 0; i < groups; i++) {
        const mid = n - 2 - 2 * i; // its larger neighbour, at mid + 1, is the partner above it
        const median = ordered[mid];
        total += median;
    }
    return total;
}
