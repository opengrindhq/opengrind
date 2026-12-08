function trianglePattern(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        const text = String(i);
        let row = "";
        for (let k = 0; k < i; k++) row += text;
        rows.push(row);
    }
    return rows;
}
