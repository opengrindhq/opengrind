function letterRows(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        let row = '';
        for (let j = n - i; j < n; j++) row += String.fromCharCode(65 + j);
        rows.push(row);
    }
    return rows;
}
