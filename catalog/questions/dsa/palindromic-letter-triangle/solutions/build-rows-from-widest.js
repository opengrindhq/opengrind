function palindromicTriangle(n) {
    const letters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    const rows = [];
    for (let k = 0; k < n; k++) {
        const half = letters.slice(0, n - k);
        rows.push(half + half.split('').reverse().join(''));
    }
    return rows;
}
