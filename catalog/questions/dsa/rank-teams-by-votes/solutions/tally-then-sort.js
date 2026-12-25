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
        for (let place = 0; place < size; place++) {
            counts.get(vote[place])[place]++;
        }
    }
    const ranked = teams.split("").sort((a, b) => {
        const countsA = counts.get(a), countsB = counts.get(b);
        for (let place = 0; place < size; place++) {
            if (countsA[place] !== countsB[place]) return countsB[place] - countsA[place];
        }
        return a < b ? -1 : 1; // the letter breaks a full tie
    });
    return ranked.join("");
}
