/**
 * @param {number[][]} matrix
 * @return {number}
 */
function matrixRank(matrix) {
    const rows = matrix.map(row => row.map(x => BigInt(x)));
    const n = rows.length, m = rows[0].length;
    let rank = 0;
    for (let col = 0; col < m; col++) {
        // The first row not used yet with a nonzero entry in this column, or n when there is none.
        let pivot = rank;
        while (pivot < n && rows[pivot][col] === 0n) pivot++;
        if (pivot === n) continue;
        [rows[rank], rows[pivot]] = [rows[pivot], rows[rank]];
        const top = rows[rank];
        const head = top[col];
        rank++;
        for (let r = rank; r < n; r++) {
            const lead = rows[r][col];
            if (lead === 0n) continue;
            // Both products hold head * lead in this column, so the entry becomes 0. No fractions are needed.
            rows[r] = rows[r].map((a, c) => head * a - lead * top[c]);
        }
    }
    return rank;
}
