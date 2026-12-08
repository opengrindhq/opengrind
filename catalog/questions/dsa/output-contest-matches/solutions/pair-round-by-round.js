function contestBracket(n) {
    let teams = [];
    for (let i = 1; i <= n; i++) teams.push(String(i));
    while (teams.length > 1) {
        const m = teams.length;
        const next = [];
        for (let i = 0; i < m / 2; i++) next.push(`(${teams[i]},${teams[m - 1 - i]})`);
        teams = next;
    }
    return teams[0];
}
