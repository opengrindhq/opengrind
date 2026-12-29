function countMonsters(levels, modulus) {
    let counts = new Array(modulus).fill(0);  // monsters of each power in the level before
    counts[2] = 1;
    let total = 1;
    for (let level = 2; level <= levels; level++) {
        const following = new Array(modulus).fill(0);  // monsters of each power in this level
        for (let p = 0; p < modulus; p++) {
            if (counts[p] === 0) continue;
            const produced = (p * p + 1) % modulus;
            for (let q = 0; q < produced; q++) {
                following[q] = (following[q] + counts[p]) % modulus;
            }
            const made = counts[p] * produced;
            total = (total + made) % modulus;
        }
        counts = following;
    }
    return total;
}
