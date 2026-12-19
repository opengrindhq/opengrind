/**
 * @param {number} n
 * @return {number[]}
 */
function countBits(n) {
    const ans = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const half = i >> 1;  // i with its last bit dropped: smaller, so its count is already in ans
        const low = i & 1;    // the last bit that was dropped
        const count = ans[half] + low;
        ans[i] = count;
    }
    return ans;
}
