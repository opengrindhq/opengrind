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
    let top = distinct.length;
    const ranks = [];
    for (const s of scores) {
        while (top > 0 && distinct[top - 1] <= s) top--;
        ranks.push(top + 1);
    }
    return ranks;
}
