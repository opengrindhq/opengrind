/**
 * @param {number[][]} image
 * @param {number} threshold
 * @return {number[][]}
 */
function regionAverages(image, threshold) {
    const m = image.length, n = image[0].length;
    // badH[r][c]: (r, c) and (r, c + 1) differ by more than the threshold.
    // badV[r][c]: (r, c) and (r + 1, c) differ by more than the threshold.
    const badH = [], badV = [];
    for (let r = 0; r < m; r++) {
        badH.push(new Array(n).fill(false));
        badV.push(new Array(n).fill(false));
        for (let c = 0; c < n; c++) {
            badH[r][c] = c + 1 < n && Math.abs(image[r][c] - image[r][c + 1]) > threshold;
            badV[r][c] = r + 1 < m && Math.abs(image[r][c] - image[r + 1][c]) > threshold;
        }
    }
    // colOk[i][j]: the side-by-side pairs between columns j and j + 1, rows i to i + 2, are all within the threshold.
    // rowOk[i][j]: the pairs between rows i and i + 1, columns j to j + 2, are all within the threshold.
    const colOk = [], rowOk = [];
    for (let i = 0; i < m; i++) {
        colOk.push(new Array(n).fill(false));
        rowOk.push(new Array(n).fill(false));
    }
    for (let i = 0; i + 2 < m; i++) {
        for (let j = 0; j < n; j++) colOk[i][j] = !(badH[i][j] || badH[i + 1][j] || badH[i + 2][j]);
    }
    for (let i = 0; i < m; i++) {
        for (let j = 0; j + 2 < n; j++) rowOk[i][j] = !(badV[i][j] || badV[i][j + 1] || badV[i][j + 2]);
    }
    // Prefix sums: pre[r][c] is the sum of every pixel above row r and left of column c.
    const pre = Array.from({length: m + 1}, () => new Array(n + 1).fill(0));
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            pre[r + 1][c + 1] = pre[r][c + 1] + pre[r + 1][c] - pre[r][c] + image[r][c];
        }
    }
    // Difference arrays: adding a value to a whole 3 x 3 patch takes four marks, so there is a spare row and column.
    const addSum = Array.from({length: m + 1}, () => new Array(n + 1).fill(0));
    const addCnt = Array.from({length: m + 1}, () => new Array(n + 1).fill(0));
    const addPatch = (d, i, j, v) => {
        d[i][j] += v;
        d[i][j + 3] -= v;
        d[i + 3][j] -= v;
        d[i + 3][j + 3] += v;
    };
    for (let i = 0; i + 2 < m; i++) {
        for (let j = 0; j + 2 < n; j++) {
            const smooth = colOk[i][j] && colOk[i][j + 1] && rowOk[i][j] && rowOk[i + 1][j];
            if (!smooth) continue;
            const whole = pre[i + 3][j + 3], above = pre[i][j + 3], left = pre[i + 3][j], corner = pre[i][j];
            const total = whole - above - left + corner;
            const level = Math.floor(total / 9);
            addPatch(addSum, i, j, level);
            addPatch(addCnt, i, j, 1);
        }
    }
    // A pixel's total is the total of the pixel above it, plus the marks so far in its own row. Counts work the same way.
    const result = Array.from({length: m}, () => new Array(n).fill(0));
    const runSum = new Array(n).fill(0), runCnt = new Array(n).fill(0);
    for (let r = 0; r < m; r++) {
        let rowSum = 0, rowCnt = 0;
        for (let c = 0; c < n; c++) {
            rowSum += addSum[r][c];
            rowCnt += addCnt[r][c];
            runSum[c] += rowSum;
            runCnt[c] += rowCnt;
            result[r][c] = runCnt[c] > 0 ? Math.floor(runSum[c] / runCnt[c]) : image[r][c];
        }
    }
    return result;
}
