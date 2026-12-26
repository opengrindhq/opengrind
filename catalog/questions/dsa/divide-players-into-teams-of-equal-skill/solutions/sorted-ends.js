function dividePlayers(skill) {
    const ranked = skill.slice().sort((a, b) => a - b);
    const n = ranked.length;
    const target = ranked[0] + ranked[n - 1];
    let total = 0;
    for (let i = 0; i < n / 2; i++) {
        const j = n - 1 - i;
        const weaker = ranked[i], stronger = ranked[j];
        const team = weaker + stronger;
        // The weakest and strongest players left must share a team, so a wrong sum ends it.
        if (team !== target) return -1;
        const product = weaker * stronger;
        total += product;
    }
    return total;
}
