/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function countSegmentSets(n, k) {
    const MOD = 1000000007;
    // ways[drawn][last] = sets of `drawn` segments that use only points 0 to last.
    const ways = Array.from({ length: k + 1 }, () => new Array(n).fill(0));
    for (let point = 0; point < n; point++) ways[0][point] = 1; // drawing nothing is one way
    for (let drawn = 1; drawn <= k; drawn++) {
        let ending = 0; // sets whose final segment ends exactly at last
        for (let last = 1; last < n; last++) {
            ending = (ending + ways[drawn - 1][last - 1]) % MOD;
            const unused = ways[drawn][last - 1]; // sets where nothing ends at last
            ways[drawn][last] = (unused + ending) % MOD;
        }
    }
    return ways[k][n - 1];
}
