function contestBracket(n) {
    let units = [];
    for (let team = 1; team <= n; team++) units.push(String(team));
    while (units.length > 1) {
        const m = units.length;
        const matches = [];
        for (let i = 0; i < m / 2; i++) {
            const j = m - 1 - i;
            const match = `(${units[i]},${units[j]})`;
            matches.push(match);
        }
        units = matches;
    }
    return units[0];
}
