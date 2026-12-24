/**
 * @param {number} n
 * @return {number}
 */
function knightDialer(n) {
    const MOD = 1000000007;
    // The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
    const moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]];
    let ways = new Array(10).fill(1);  // how many numbers end on each digit: one each at length 1
    for (let jump = 1; jump < n; jump++) {
        const after = new Array(10).fill(0);
        for (let digit = 0; digit < 10; digit++) {
            let arriving = 0;
            for (const source of moves[digit]) {
                arriving = (arriving + ways[source]) % MOD;
            }
            after[digit] = arriving;
        }
        ways = after;
    }
    let total = 0;
    for (const count of ways) total = (total + count) % MOD;
    return total;
}
