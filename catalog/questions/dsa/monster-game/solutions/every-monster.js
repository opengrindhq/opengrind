function countMonsters(levels, modulus) {
    let current = [2];  // the power of every monster in the level before
    let total = 1;
    for (let level = 2; level <= levels; level++) {
        const following = [];  // the power of every monster in this level
        for (const power of current) {
            const produced = (power * power + 1) % modulus;
            for (let child = 0; child < produced; child++) {
                following.push(child);
            }
            total += produced;
        }
        current = following;
    }
    return total % modulus;
}
