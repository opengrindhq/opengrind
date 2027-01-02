function letterRows(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const first = n - i;
        let row = '';
        for (let j = first; j < n; j++) {
            const letter = String.fromCharCode(65 + j);
            row += letter;
        }
        rows.push(row);
    }
    return rows;
}
