function roundRobinRanking(companies) {
    const lists = companies.map(c => [...c].sort((a, b) => b - a));
    let longest = 0;
    for (const c of lists) longest = Math.max(longest, c.length);
    const out = [];
    for (let place = 0; place < longest; place++) {
        const thisRound = [];
        for (const c of lists) {
            if (place < c.length) thisRound.push(c[place]);
        }
        out.push(...thisRound);
    }
    return out;
}
