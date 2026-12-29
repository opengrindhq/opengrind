function contestBracket(n) {
    let units = [];
    let strongest = [];
    for (let team = 1; team <= n; team++) {
        units.push(String(team));
        strongest.push(team);
    }
    while (units.length > 1) {
        const m = units.length;
        const taken = new Array(m).fill(false);
        const matches = [];
        const leaders = [];
        for (let i = 0; i < m / 2; i++) {
            // Read the whole list for the strongest and the weakest unit not taken yet.
            let best = -1;
            let worst = -1;
            for (let k = 0; k < m; k++) {
                if (taken[k]) continue;
                if (best === -1 || strongest[k] < strongest[best]) best = k;
                if (worst === -1 || strongest[k] > strongest[worst]) worst = k;
            }
            taken[best] = true;
            taken[worst] = true;
            const match = `(${units[best]},${units[worst]})`;
            matches.push(match);
            leaders.push(strongest[best]);
        }
        units = matches;
        strongest = leaders;
    }
    return units[0];
}
