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
        const lost = (losses.get(loser) || 0) + 1;
        losses.set(loser, lost);
    }
    const players = [...losses.keys()].sort((a, b) => a - b);
    const zero = [];
    const one = [];
    for (const player of players) {
        const total = losses.get(player);
        if (total === 0) {
            zero.push(player);
        } else if (total === 1) {
            one.push(player);
        }
    }
    return [zero, one];
}
