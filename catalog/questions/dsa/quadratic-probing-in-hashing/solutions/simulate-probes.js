function quadraticProbeTable(n, keys) {
    const table = new Array(n).fill(-1);
    for (const x of keys) {
        const home = x % n;
        const tried = new Array(n).fill(false);
        for (let i = 0; ; i++) {
            const jump = i * i;
            const slot = (home + jump) % n;
            if (tried[slot]) {
                break;
            }
            tried[slot] = true;
            if (table[slot] === -1) {
                table[slot] = x;
                break;
            }
        }
    }
    return table;
}
