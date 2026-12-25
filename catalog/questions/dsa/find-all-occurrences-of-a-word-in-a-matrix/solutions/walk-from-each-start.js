function countOccurrences(matrix, word) {
    const rows = matrix.length, cols = matrix[0].length;
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));

    function walk(r, c, k) {
        if (k === word.length) return 1;
        const wanted = word[k];
        let total = 0;
        seen[r][c] = true;
        for (let dr = -1; dr <= 1; dr++)
            for (let dc = -1; dc <= 1; dc++) {
                if (dr === 0 && dc === 0) continue;
                const nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                if (seen[nr][nc] || matrix[nr][nc] !== wanted) continue;
                total += walk(nr, nc, k + 1);
            }
        seen[r][c] = false;
        return total;
    }

    let count = 0;
    for (let r = 0; r < rows; r++)
        for (let c = 0; c < cols; c++)
            if (matrix[r][c] === word[0]) {
                const ways = walk(r, c, 1);
                count += ways;
            }
    return count;
}
