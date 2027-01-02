function findPattern(matrix, pattern) {
    const rows = matrix.length, cols = matrix[0].length;
    const pr = pattern.length, pc = pattern[0].length;
    const isDigit = (ch) => ch >= '0' && ch <= '9';
    for (let top = 0; top + pr <= rows; top++) {
        for (let left = 0; left + pc <= cols; left++) {
            let ok = true;
            // Number the block's cells from 0, row by row.
            for (let cell = 0; cell < pr * pc && ok; cell++) {
                const i = Math.floor(cell / pc), j = cell % pc;
                const ch = pattern[i][j], d = matrix[top + i][left + j];
                if (isDigit(ch)) {
                    ok = Number(ch) === d;
                    continue;
                }
                for (let earlier = 0; earlier < cell && ok; earlier++) {
                    const i2 = Math.floor(earlier / pc), j2 = earlier % pc;
                    const ch2 = pattern[i2][j2], d2 = matrix[top + i2][left + j2];
                    // Same letter must mean same digit, and the other way round.
                    if (!isDigit(ch2) && (ch === ch2) !== (d === d2)) ok = false;
                }
            }
            if (ok) return [top, left];
        }
    }
    return [-1, -1];
}
