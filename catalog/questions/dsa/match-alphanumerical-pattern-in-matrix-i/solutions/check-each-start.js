function findPattern(matrix, pattern) {
    const rows = matrix.length, cols = matrix[0].length;
    const pr = pattern.length, pc = pattern[0].length;
    for (let top = 0; top + pr <= rows; top++) {
        for (let left = 0; left + pc <= cols; left++) {
            const letterToDigit = new Array(26).fill(-1);
            const digitToLetter = new Array(10).fill(-1);
            let ok = true;
            for (let i = 0; i < pr && ok; i++) {
                for (let j = 0; j < pc && ok; j++) {
                    const ch = pattern[i][j];
                    const d = matrix[top + i][left + j];
                    const idx = ch.charCodeAt(0) - 97;
                    if (ch >= '0' && ch <= '9') {
                        ok = Number(ch) === d;
                    } else if (letterToDigit[idx] !== -1) {
                        ok = letterToDigit[idx] === d;
                    } else if (digitToLetter[d] !== -1) {
                        ok = false;
                    } else {
                        letterToDigit[idx] = d;
                        digitToLetter[d] = idx;
                    }
                }
            }
            if (ok) return [top, left];
        }
    }
    return [-1, -1];
}
