/**
 * @param {number} n
 * @return {number}
 */
function knightDialer(n) {
    const MOD = 1000000007;
    // The digits the knight can jump to from each digit.
    const moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]];
    let ways = new Array(10).fill(1);
    for (let step = 1; step < n; step++) {
        const next = new Array(10).fill(0);
        for (let digit = 0; digit < 10; digit++) {
            for (const from of moves[digit]) {
                next[digit] = (next[digit] + ways[from]) % MOD;
            }
        }
        ways = next;
    }
    return ways.reduce((sum, w) => (sum + w) % MOD, 0);
}
