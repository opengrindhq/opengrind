function mostVisited(n, rounds) {
    const visits = new Array(n + 1).fill(0);
    let current = rounds[0];
    visits[current]++;
    for (const target of rounds.slice(1)) {
        while (current !== target) {
            current = (current % n) + 1;
            visits[current]++;
        }
    }
    const top = Math.max(...visits);
    const result = [];
    for (let sector = 1; sector <= n; sector++) {
        if (visits[sector] === top) result.push(sector);
    }
    return result;
}
