/**
 * @param {number[][]} mat
 * @return {number}
 */
function maxIncreasingCells(mat) {
    const rows = mat.length;
    const cols = mat[0].length;
    const cells = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) cells.push([mat[r][c], r, c]);
    }
    cells.sort((a, b) => b[0] - a[0]);
    const rowBest = new Array(rows).fill(0);
    const colBest = new Array(cols).fill(0);
    let answer = 0;
    let i = 0;
    while (i < cells.length) {
        let j = i;
        while (j < cells.length && cells[j][0] === cells[i][0]) j++;
        const lengths = [];
        for (let k = i; k < j; k++) {
            const r = cells[k][1];
            const c = cells[k][2];
            const bestNext = Math.max(rowBest[r], colBest[c]);
            const length = 1 + bestNext;
            lengths.push(length);
            answer = Math.max(answer, length);
        }
        for (let k = i; k < j; k++) {
            const r = cells[k][1];
            const c = cells[k][2];
            const found = lengths[k - i];
            rowBest[r] = Math.max(rowBest[r], found);
            colBest[c] = Math.max(colBest[c], found);
        }
        i = j;
    }
    return answer;
}
