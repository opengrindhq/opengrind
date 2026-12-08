function starTriangle(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        rows.push('*'.repeat(i));
    }
    return rows;
}
