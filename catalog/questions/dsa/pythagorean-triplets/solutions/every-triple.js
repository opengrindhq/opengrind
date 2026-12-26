function hasPythagoreanTriplet(nums) {
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                // The three values in increasing order, so c is the largest.
                const [a, b, c] = [nums[i], nums[j], nums[k]].sort((x, y) => x - y);
                const total = a * a + b * b;
                const target = c * c;
                if (total === target) return true;
            }
        }
    }
    return false;
}
