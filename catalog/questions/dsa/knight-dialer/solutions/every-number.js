/**
 * @param {number} n
 * @return {number}
 */
function knightDialer(n) {
    const MOD = 1000000007;
    // The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
    const moves = [[4, 6], [6, 8], [7, 9], [4, 8], [0, 3, 9], [], [0, 1, 7], [2, 6], [1, 3], [2, 4]];
    let ends_on = moves.map((_, digit) => [String(digit)]);  // every number so far, kept by its last digit
    for (let jump = 1; jump < n; jump++) {
        const longer = moves.map(() => []);
        for (let digit = 0; digit < 10; digit++) {
            for (const source of moves[digit]) {
                for (const number of ends_on[source]) {
                    longer[digit].push(number + digit);
                }
            }
        }
        ends_on = longer;
    }
    let total = 0;
    for (const numbers of ends_on) total += numbers.length;
    return total % MOD;
}
