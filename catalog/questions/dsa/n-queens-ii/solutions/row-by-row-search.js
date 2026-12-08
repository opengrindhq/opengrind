function totalNQueens(n) {
    const cols = new Array(n).fill(false);
    const slash = new Array(2 * n).fill(false);
    const back = new Array(2 * n).fill(false);

    function place(row) {
        if (row === n) {
            return 1;
        }
        let found = 0;
        for (let col = 0; col < n; col++) {
            const up = row + col;
            const down = row - col + n;
            if (cols[col] || slash[up] || back[down]) {
                continue;
            }
            cols[col] = true;
            slash[up] = true;
            back[down] = true;
            found += place(row + 1);
            cols[col] = false;
            slash[up] = false;
            back[down] = false;
        }
        return found;
    }

    return place(0);
}
