/**
 * @param {number[]} nums
 * @param {number[]} target
 * @return {number}
 */
function makeSimilar(nums, target) {
    let total = 0;
    for (let parity = 0; parity < 2; parity++) {
        const start = nums.filter((x) => x % 2 === parity).sort((x, y) => x - y);
        const goal = target.filter((y) => y % 2 === parity).sort((x, y) => x - y);
        for (let k = 0; k < start.length; k++) {
            const have = start[k];
            const want = goal[k];
            const gap = Math.abs(have - want);
            total += gap;
        }
    }
    return total / 4;
}
