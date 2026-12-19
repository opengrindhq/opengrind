/**
 * @param {number} n
 * @return {number[]}
 */
function countBits(n) {
    const ans = [];
    for (let i = 0; i <= n; i++) {
        let count = 0;
        let x = i;
        while (x) {
            count += x & 1;  // add the lowest bit
            x >>= 1;         // then drop it
        }
        ans.push(count);
    }
    return ans;
}
