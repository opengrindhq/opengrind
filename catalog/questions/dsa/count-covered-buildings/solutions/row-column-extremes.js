function countCovered(n, xs, ys) {
    const rowLo = new Array(n + 1).fill(n + 1);
    const rowHi = new Array(n + 1).fill(0);
    const colLo = new Array(n + 1).fill(n + 1);
    const colHi = new Array(n + 1).fill(0);
    for (let i = 0; i < xs.length; i++) {
        const x = xs[i], y = ys[i];
        rowLo[y] = Math.min(rowLo[y], x);
        rowHi[y] = Math.max(rowHi[y], x);
        colLo[x] = Math.min(colLo[x], y);
        colHi[x] = Math.max(colHi[x], y);
    }
    let count = 0;
    for (let i = 0; i < xs.length; i++) {
        const x = xs[i], y = ys[i];
        if (rowLo[y] < x && x < rowHi[y] && colLo[x] < y && y < colHi[x]) count++;
    }
    return count;
}
