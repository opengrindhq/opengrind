function countMonsters(levels, modulus) {
    let counts = new Array(modulus).fill(0);
    counts[2] = 1;
    let total = 1;
    for (let level = 1; level < levels; level++) {
        const next = new Array(modulus).fill(0);
        for (let p = 0; p < modulus; p++) {
            if (counts[p] === 0) continue;
            const produced = (p * p + 1) % modulus;
            for (let q = 0; q < produced; q++) {
                next[q] = (next[q] + counts[p]) % modulus;
            }
        }
        counts = next;
        for (const c of counts) total = (total + c) % modulus;
    }
    return total;
}
