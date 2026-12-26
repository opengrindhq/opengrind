/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function findChampion(n, edges) {
    const beaten = new Array(n).fill(false);
    for (const [, weaker] of edges) {
        beaten[weaker] = true;
    }
    let unbeaten = -1, count = 0;
    for (let team = 0; team < n; team++) {
        if (!beaten[team]) {
            count++;
            unbeaten = team;
        }
    }
    return count === 1 ? unbeaten : -1;
}
