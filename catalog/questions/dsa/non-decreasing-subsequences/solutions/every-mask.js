function findSubsequences(nums) {
    const n = nums.length;
    // Two arrays with the same numbers are different objects, so each run is kept under its text.
    const found = new Map();
    for (let mask = 0; mask < 1 << n; mask++) {
        // One bit for each position: 1 takes the entry there, 0 leaves it.
        const bits = nums.map((_, i) => (mask >> i) & 1);
        const picked = nums.filter((_, i) => bits[i]);
        if (picked.length >= 2 && picked.every((value, i) => i === 0 || picked[i - 1] <= value)) {
            found.set(picked.join(","), picked);
        }
    }
    return [...found.values()];
}
