function sizeGapAfterEdges(n, edges) {
    const parent = Array.from({length: n}, (_, i) => i);
    const size = new Array(n).fill(1);
    const rootOf = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let even = 0, odd = 0, gap = 0;
    const result = [];
    for (const [u, v] of edges) {
        let a = rootOf(u), b = rootOf(v);
        if (a !== b) {
            for (const r of [a, b]) {
                if (size[r] >= 2) {
                    if (size[r] % 2 === 0) even--; else odd--;
                }
            }
            if (size[a] < size[b]) [a, b] = [b, a];
            const kept = size[a], moved = size[b];
            const merged = kept + moved;
            parent[b] = a;
            size[a] = merged;
            if (merged % 2 === 0) even++; else odd++;
        }
        gap = Math.abs(even - odd);
        result.push(gap);
    }
    return result;
}
