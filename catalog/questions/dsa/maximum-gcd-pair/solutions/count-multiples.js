/**
 * @param {number[]} nums
 * @return {number}
 */
function maxGcdPair(nums) {
    let top = 0;
    for (const x of nums) top = Math.max(top, x);
    const count = new Array(top + 1).fill(0);
    for (const x of nums) count[x]++;
    for (let d = top; d >= 1; d--) {
        let total = 0;
        for (let m = d; m <= top; m += d) {
            total += count[m];
            if (total >= 2) break;
        }
        if (total >= 2) return d;
    }
    return 1;
}
