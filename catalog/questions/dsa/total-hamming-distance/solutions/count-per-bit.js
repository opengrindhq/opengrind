function totalHammingDistance(nums) {
    const n = nums.length;
    let total = 0;
    for (let bit = 0; bit < 30; bit++) {
        let ones = 0;
        for (const x of nums) {
            ones += (x >> bit) & 1;
        }
        // A pair differs in this column when one number has a 1 there and the other has a 0.
        total += ones * (n - ones);
    }
    return total;
}
