/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function findChampion(n, edges) {
    let unbeaten = -1, count = 0;
    for (let team = 0; team < n; team++) {
        // Go back over the edges until one names this team as the weaker team.
        const isBeaten = edges.some(([, weaker]) => weaker === team);
        if (!isBeaten) {
            count++;
            unbeaten = team;
        }
    }
    return count === 1 ? unbeaten : -1;
}
