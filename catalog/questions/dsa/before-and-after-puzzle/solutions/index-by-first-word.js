function beforeAndAfter(phrases) {
    const words = phrases.map(p => p.split(" "));
    const byFirst = new Map();
    words.forEach((w, j) => {
        if (!byFirst.has(w[0])) byFirst.set(w[0], []);
        byFirst.get(w[0]).push(j);
    });
    const merged = new Set();
    words.forEach((wi, i) => {
        for (const j of byFirst.get(wi[wi.length - 1]) || []) {
            if (j !== i) merged.add([...wi, ...words[j].slice(1)].join(" "));
        }
    });
    return [...merged].sort();
}
