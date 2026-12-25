function findDifferentBinaryString(nums) {
    const n = nums.length;
    const taken = new Set(nums);
    // Only n strings are taken, so one of these n + 1 candidates is free.
    for (let value = 0; value <= n; value++) {
        const candidate = value.toString(2).padStart(n, "0");
        if (!taken.has(candidate)) return candidate;
    }
    return "";  // never reached
}
