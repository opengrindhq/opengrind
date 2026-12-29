function distinctAverages(nums) {
    const ordered = [...nums].sort((a, b) => a - b);
    const n = ordered.length;
    const sums = new Set();
    for (let i = 0; i < n / 2; i++) {
        const j = n - 1 - i;
        const low = ordered[i];
        const high = ordered[j];
        const total = low + high;
        sums.add(total);
    }
    return sums.size;
}
