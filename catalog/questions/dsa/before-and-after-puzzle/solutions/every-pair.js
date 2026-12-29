function beforeAndAfter(phrases) {
    const n = phrases.length;
    const words = phrases.map(p => p.split(" "));
    const merged = new Set();
    for (let i = 0; i < n; i++) {
        const last = words[i][words[i].length - 1];
        for (let j = 0; j < n; j++) {
            if (j !== i && words[j][0] === last) {
                merged.add([...words[i], ...words[j].slice(1)].join(" "));
            }
        }
    }
    return [...merged].sort();
}
