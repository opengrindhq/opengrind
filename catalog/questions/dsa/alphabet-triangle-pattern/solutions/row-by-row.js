function alphabetTriangle(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        let row = '';
        for (let k = 0; k < i; k++) {
            row += String.fromCharCode(65 + (i - 1) + k);
        }
        rows.push(row);
    }
    return rows;
}
