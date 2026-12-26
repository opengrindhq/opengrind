/**
 * @param {number[][]} mat
 * @param {number} k
 * @return {number[]}
 */
function kWeakestRows(mat, k) {
    const chosen = [];
    const remaining = mat.map((_, i) => i);
    for (let round = 0; round < k; round++) {
        let best = -1, fewest = mat[0].length + 1;
        for (const i of remaining) {
            let guards = 0; // every cell of the row, counted again each round
            for (const cell of mat[i]) guards += cell;
            if (guards < fewest) { // on a tie the earlier row stays
                best = i;
                fewest = guards;
            }
        }
        chosen.push(best);
        remaining.splice(remaining.indexOf(best), 1);
    }
    return chosen;
}
