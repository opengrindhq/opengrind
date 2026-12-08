function pattern(n) {
    const rows = [];
    for (let i = 1; i <= n; i++) {
        let s = ' '.repeat(n - i);
        for (let d = 1; d <= i; d++) s += d;
        for (let d = i - 1; d >= 1; d--) s += d;
        rows.push(s);
    }
    return rows;
}
