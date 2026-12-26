/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function numSubseq(nums, target) {
    const MOD = 1000000007;
    const a = nums.slice().sort((x, y) => x - y);
    const n = a.length;
    const power = new Array(n + 1).fill(1);
    for (let i = 1; i <= n; i++) {
        power[i] = (power[i - 1] * 2) % MOD;
    }
    let count = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i; j < n; j++) {
            const ends = a[i] + a[j];
            if (ends > target) break;
            let added = 1;
            if (i < j) {
                const between = j - i - 1;
                added = power[between];
            }
            count = (count + added) % MOD;
        }
    }
    return count;
}
