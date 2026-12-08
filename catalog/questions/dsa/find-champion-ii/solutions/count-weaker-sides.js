/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function findChampion(n, edges) {
    const weakerSide = new Array(n).fill(false);
    for (const [, weaker] of edges) {
        weakerSide[weaker] = true;
    }
    let champion = -1, count = 0;
    for (let team = 0; team < n; team++) {
        if (!weakerSide[team]) {
            count++;
            champion = team;
        }
    }
    return count === 1 ? champion : -1;
}
