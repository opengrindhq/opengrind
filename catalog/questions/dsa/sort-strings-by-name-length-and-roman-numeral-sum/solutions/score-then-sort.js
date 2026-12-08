function sortEntries(entries) {
    const values = {I: 1, V: 5, X: 10, L: 50, C: 100, D: 500, M: 1000};
    const scoreOf = (entry) => {
        const space = entry.indexOf(' ');
        const numeral = entry.slice(space + 1);
        let total = 0;
        for (let i = 0; i < numeral.length; i++) {
            const v = values[numeral[i]];
            if (i + 1 < numeral.length && v < values[numeral[i + 1]]) total -= v;
            else total += v;
        }
        return space + total;
    };
    return entries
        .map((entry) => ({entry, score: scoreOf(entry)}))
        .sort((a, b) => a.score - b.score)
        .map((item) => item.entry);
}
