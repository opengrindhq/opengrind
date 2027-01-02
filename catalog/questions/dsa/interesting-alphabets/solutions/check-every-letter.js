function letterRows(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        let row = '';
        for (let j = 0; j < n; j++) {
            const letter = String.fromCharCode(65 + j);
            const back = n - j;
            if (back <= i) row += letter;
        }
        rows.push(row);
    }
    return rows;
}
