/**
 * @param {string[]} votes
 * @return {string}
 */
function rankTeams(votes) {
    const teams = votes[0];
    const size = teams.length;
    const counts = new Map();
    for (const team of teams) {
        counts.set(team, new Array(size).fill(0));
    }
    for (const vote of votes) {
        for (let position = 0; position < vote.length; position++) {
            counts.get(vote[position])[position]++;
        }
    }
    const order = teams.split("").sort((a, b) => {
        const ca = counts.get(a), cb = counts.get(b);
        for (let p = 0; p < size; p++) {
            if (ca[p] !== cb[p]) return cb[p] - ca[p];
        }
        return a < b ? -1 : a > b ? 1 : 0;
    });
    return order.join("");
}
