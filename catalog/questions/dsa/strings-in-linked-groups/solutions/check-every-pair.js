function groupStrings(words) {
    const n = words.length;
    const sets = words.map((word) => new Set(word));
    const parent = Array.from({length: n}, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) x = parent[x];
        return x;
    };
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            let shared = 0;
            for (const ch of sets[i]) if (sets[j].has(ch)) shared++;
            const diff = sets[i].size + sets[j].size - 2 * shared;  // letters that only one of the two sets has
            const sameSize = sets[i].size === sets[j].size;
            const linked = diff <= 1 || (diff === 2 && sameSize);
            if (linked) {
                const rootI = find(i);
                const rootJ = find(j);
                parent[rootI] = rootJ;
            }
        }
    }
    const sizes = new Map();
    for (let i = 0; i < n; i++) {
        const root = find(i);
        sizes.set(root, (sizes.get(root) || 0) + 1);
    }
    const largest = [...sizes.values()].reduce((a, b) => Math.max(a, b), 0);
    return [sizes.size, largest];
}
