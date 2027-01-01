function canFormCircle(words) {
    const outDeg = new Array(26).fill(0);
    const inDeg = new Array(26).fill(0);
    const parent = Array.from({length: 26}, (_, i) => i);
    const used = new Array(26).fill(false);
    const findRoot = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const w of words) {
        const a = w.charCodeAt(0) - 97;
        const b = w.charCodeAt(w.length - 1) - 97;
        outDeg[a]++;
        inDeg[b]++;
        used[a] = true;
        used[b] = true;
        const rootA = findRoot(a), rootB = findRoot(b);
        parent[rootA] = rootB;  // no change when they are already one group
    }
    for (let c = 0; c < 26; c++) {
        if (outDeg[c] !== inDeg[c]) return false;
    }
    let root = -1;
    for (let c = 0; c < 26; c++) {
        if (!used[c]) continue;
        const r = findRoot(c);
        if (root === -1) root = r;
        else if (r !== root) return false;
    }
    return true;
}
