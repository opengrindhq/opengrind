/**
 * @param {number[][]} grid
 * @return {number}
 */
function deleteGreatestValue(grid) {
    // A value taken out becomes 0, which is smaller than every real value.
    const rows = grid.map((row) => [...row]);
    const n = rows[0].length;
    let total = 0;
    for (let turn = 1; turn <= n; turn++) {
        const taken = [];
        const spots = [];
        for (const row of rows) {
            const spot = row.indexOf(Math.max(...row));
            taken.push(row[spot]);
            spots.push(spot);
            row[spot] = 0;
        }
        const best = Math.max(...taken);
        total += best;
    }
    return total;
}
