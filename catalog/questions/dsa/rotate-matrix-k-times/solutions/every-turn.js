function rotateMatrixKTimes(matrix, k) {
    const m = matrix.length, n = matrix[0].length;
    for (let turn = 1; turn <= k; turn++) {
        for (let ring = 0; ring < Math.floor(Math.min(m, n) / 2); ring++) {
            const top = ring, bottom = m - 1 - ring, left = ring, right = n - 1 - ring;
            const cells = [];
            for (let j = left; j <= right; j++) cells.push([top, j]);
            for (let i = top + 1; i <= bottom; i++) cells.push([i, right]);
            for (let j = right - 1; j >= left; j--) cells.push([bottom, j]);
            for (let i = bottom - 1; i > top; i--) cells.push([i, left]);
            const size = cells.length;
            const vals = cells.map(([i, j]) => matrix[i][j]);
            for (let q = 0; q < size; q++) {
                const [i, j] = cells[q];
                matrix[i][j] = vals[(q - 1 + size) % size];
            }
        }
    }
}
