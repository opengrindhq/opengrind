function quadraticProbeTable(n, keys) {
    const table = new Array(n).fill(-1);
    for (const x of keys) {
        const home = x % n;
        const tried = [];
        for (let i = 0; ; i++) {
            const jump = i * i;
            const slot = (home + jump) % n;
            // Reads the whole list of slots this key has tried.
            if (tried.includes(slot)) {
                break;
            }
            tried.push(slot);
            if (table[slot] === -1) {
                table[slot] = x;
                break;
            }
        }
    }
    return table;
}
