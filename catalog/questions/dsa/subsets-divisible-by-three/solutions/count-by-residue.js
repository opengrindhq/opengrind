/**
 * @param {number[]} nums
 * @return {number}
 */
function countGroups(nums) {
    const counts = [0, 0, 0];
    for (const value of nums) {
        const remainder = value % 3;
        counts[remainder]++;
    }
    const [c0, c1, c2] = counts;
    // p for a pair, t for a triple. The digits are the remainders in it.
    const p00 = c0 * (c0 - 1) / 2;
    const p12 = c1 * c2;
    const t000 = c0 * (c0 - 1) * (c0 - 2) / 6;
    const t111 = c1 * (c1 - 1) * (c1 - 2) / 6;
    const t222 = c2 * (c2 - 1) * (c2 - 2) / 6;
    const t012 = c0 * c1 * c2;
    const total = p00 + p12 + t000 + t111 + t222 + t012;
    return total;
}
