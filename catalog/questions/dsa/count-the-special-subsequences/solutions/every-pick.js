/**
 * @param {number[]} nums
 * @return {number}
 */
function countSpecialSubsequences(nums) {
    const MOD = 1000000007;
    // Each pick is a list of positions. zeros: picks of only 0s; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
    let zeros = [], ones = [], twos = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        if (x === 0) {
            const longer = zeros.map(pick => [...pick, i]);
            const started = [[i]];
            zeros = [...zeros, ...longer, ...started];
        } else if (x === 1) {
            const longer = ones.map(pick => [...pick, i]);
            const started = zeros.map(pick => [...pick, i]);
            ones = [...ones, ...longer, ...started];
        } else {
            const longer = twos.map(pick => [...pick, i]);
            const started = ones.map(pick => [...pick, i]);
            twos = [...twos, ...longer, ...started];
        }
    }
    return twos.length % MOD;
}
