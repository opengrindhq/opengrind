/**
 * @param {number[][]} matches
 * @return {number[][]}
 */
function findWinners(matches) {
    const losses = new Map();
    for (const [winner, loser] of matches) {
        if (!losses.has(winner)) {
            losses.set(winner, 0);
        }
        losses.set(loser, (losses.get(loser) || 0) + 1);
    }
    const players = [...losses.keys()].sort((a, b) => a - b);
    const zero = players.filter((p) => losses.get(p) === 0);
    const one = players.filter((p) => losses.get(p) === 1);
    return [zero, one];
}
