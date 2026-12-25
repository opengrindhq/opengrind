/**
 * @param {number[]} leaderboard
 * @param {number[]} scores
 * @return {number[]}
 */
function climbLeaderboard(leaderboard, scores) {
    const distinct = [];
    for (const s of leaderboard) {
        if (distinct.length === 0 || distinct[distinct.length - 1] !== s) distinct.push(s);
    }
    let above = distinct.length;
    const ranks = [];
    for (const s of scores) {
        while (above > 0 && distinct[above - 1] <= s) above--;
        ranks.push(above + 1);
    }
    return ranks;
}
