function beforeAndAfter(phrases) {
    const words = phrases.map(p => p.split(" "));
    const byFirst = new Map();
    words.forEach((w, i) => {
        if (!byFirst.has(w[0])) byFirst.set(w[0], []);
        byFirst.get(w[0]).push(i);
    });
    const merged = new Set();
    words.forEach((w, i) => {
        const last = w[w.length - 1];
        const partners = byFirst.get(last) || [];
        for (const j of partners) {
            if (j !== i) merged.add([...w, ...words[j].slice(1)].join(" "));
        }
    });
    return [...merged].sort();
}
