/**
 * @param {string[]} votes
 * @return {string}
 */
function rankTeams(votes) {
    const teams = votes[0];
    const size = teams.length;

    function tally(team) {
        const counts = new Array(size).fill(0);
        for (let place = 0; place < size; place++) {
            for (const vote of votes) {
                if (vote[place] === team) counts[place]++;
            }
        }
        return counts;
    }

    const ranked = teams.split("").sort((a, b) => {
        const countsA = tally(a), countsB = tally(b);
        for (let place = 0; place < size; place++) {
            if (countsA[place] !== countsB[place]) return countsB[place] - countsA[place];
        }
        return a < b ? -1 : 1; // every place ties, so the alphabet decides
    });
    return ranked.join("");
}
