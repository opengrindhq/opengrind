function totalHammingDistance(nums) {
    const n = nums.length;
    let total = 0;
    for (let bit = 0; bit < 30; bit++) {
        let ones = 0;
        for (const x of nums) {
            ones += (x >> bit) & 1;
        }
        const zeros = n - ones;
        // A pair differs in this column when one number has a 1 there and the other has a 0.
        const differ = ones * zeros;
        total += differ;
    }
    return total;
}
