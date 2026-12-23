/**
 * @param {number} numRows
 * @return {number[][]}
 */
function generate(numRows) {
    const rows = [];
    for (let i = 0; i < numRows; i++) {
        const row = [];
        for (let j = 0; j <= i; j++) {
            const ways = comb(i, j);  // the ways to choose j items from i
            row.push(ways);
        }
        rows.push(row);
    }
    return rows;
}

function comb(i, j) {
    let ways = 1;
    const picks = Math.min(j, i - j);  // choosing j items leaves out i - j, so take the smaller count
    for (let k = 1; k <= picks; k++) {
        ways = ways * (i - picks + k) / k;  // always divides exactly
    }
    return ways;
}
