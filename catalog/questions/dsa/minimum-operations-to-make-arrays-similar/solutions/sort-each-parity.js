/**
 * @param {number[]} nums
 * @param {number[]} target
 * @return {number}
 */
function makeSimilar(nums, target) {
    let total = 0;
    for (let parity = 0; parity < 2; parity++) {
        const a = nums.filter((x) => x % 2 === parity).sort((x, y) => x - y);
        const b = target.filter((y) => y % 2 === parity).sort((x, y) => x - y);
        for (let k = 0; k < a.length; k++) {
            total += Math.abs(a[k] - b[k]);
        }
    }
    return total / 4;
}
