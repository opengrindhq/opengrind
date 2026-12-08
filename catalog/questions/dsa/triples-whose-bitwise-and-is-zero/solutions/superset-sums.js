/**
 * @param {number[]} nums
 * @return {number}
 */
function countTriplets(nums) {
    const bits = 16;
    const size = 1 << bits;
    // supersets[m] ends up as how many values contain every bit of the mask m.
    const supersets = new Array(size).fill(0);
    for (const x of nums) supersets[x]++;
    for (let bit = 0; bit < bits; bit++) {
        for (let mask = 0; mask < size; mask++) {
            if (((mask >> bit) & 1) === 0) supersets[mask] += supersets[mask | (1 << bit)];
        }
    }
    let total = 0;
    for (let mask = 0; mask < size; mask++) {
        const c = supersets[mask];
        const term = c * c * c;
        let ones = 0;
        for (let m = mask; m > 0; m >>= 1) ones += m & 1;
        total += ones % 2 === 1 ? -term : term;
    }
    return total;
}
