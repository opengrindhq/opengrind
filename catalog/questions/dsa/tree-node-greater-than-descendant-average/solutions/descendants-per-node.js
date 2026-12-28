function isStable(values, parent) {
    const n = values.length;
    const children = Array.from({length: n}, () => []);
    for (let i = 0; i < n; i++) {
        if (parent[i] !== -1) children[parent[i]].push(i);
    }

    for (let u = 0; u < n; u++) {
        // Walk everything below u: the list grows as each node adds its children.
        const below = children[u].slice();
        let total = 0;
        for (const v of below) {
            total += values[v];
            for (const c of children[v]) below.push(c);
        }
        const count = below.length;
        const scaled = values[u] * count; // compared with the total, so nothing is divided
        if (count > 0 && scaled <= total) return "UNSTABLE";
    }
    return "STABLE";
}
