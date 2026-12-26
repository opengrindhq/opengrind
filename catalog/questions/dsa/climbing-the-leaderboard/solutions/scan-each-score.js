/**
 * @param {number[]} leaderboard
 * @param {number[]} scores
 * @return {number[]}
 */
function climbLeaderboard(leaderboard, scores) {
    const ranks = [];
    for (const s of scores) {
        const above = new Set();
        for (const x of leaderboard) {
            if (x > s) above.add(x);
        }
        ranks.push(above.size + 1);
    }
    return ranks;
}
