/**
 * @param {number[][]} matches
 * @return {number[][]}
 */
function findWinners(matches) {
    const players = [...new Set(matches.flat())].sort((a, b) => a - b);
    const zero = [];
    const one = [];
    for (const player of players) {
        let lost = 0;
        for (const [, loser] of matches) {
            if (loser === player) {
                lost++;
            }
        }
        if (lost === 0) {
            zero.push(player);
        } else if (lost === 1) {
            one.push(player);
        }
    }
    return [zero, one];
}
