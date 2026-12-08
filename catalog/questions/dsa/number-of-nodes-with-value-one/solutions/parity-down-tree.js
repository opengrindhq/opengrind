function countOnes(n, queries) {
    const flip = new Array(n + 1).fill(0);
    const value = new Array(n + 1).fill(0);
    for (const q of queries) flip[q] ^= 1;
    let total = 0;
    for (let v = 1; v <= n; v++) {
        value[v] = value[Math.floor(v / 2)] ^ flip[v];
        total += value[v];
    }
    return total;
}
