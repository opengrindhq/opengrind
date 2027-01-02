/**
 * @param {number[]} nums
 * @return {number}
 */
function subsequencesWithMiddleMode(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    let total = 0;
    // Look at every choice of five positions and check its counts.
    for (let p = 0; p < n; p++) {
        for (let q = p + 1; q < n; q++) {
            for (let r = q + 1; r < n; r++) {
                for (let s = r + 1; s < n; s++) {
                    for (let t = s + 1; t < n; t++) {
                        const five = [nums[p], nums[q], nums[r], nums[s], nums[t]];
                        const middle = five[2];
                        let copies = 0;
                        let rival = 0;  // the highest count among the other values
                        for (const v of five) {
                            let same = 0;
                            for (const w of five) if (w === v) same++;
                            if (v === middle) copies = same;
                            else rival = Math.max(rival, same);
                        }
                        if (copies > rival) total++;
                    }
                }
            }
        }
    }
    return total % MOD;
}
