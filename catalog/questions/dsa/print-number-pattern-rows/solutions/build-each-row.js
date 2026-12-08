function printPattern(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const row = new Array(i).fill('2');
        row[0] = '1';
        row[i - 1] = '1';
        rows.push(row.join(''));
    }
    return rows;
}
