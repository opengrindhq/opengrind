function alphabetTriangle(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const start = i - 1;
        let row = '';
        for (let k = 0; k < i; k++) {
            const position = start + k;
            row += String.fromCharCode(65 + position);
        }
        rows.push(row);
    }
    return rows;
}
