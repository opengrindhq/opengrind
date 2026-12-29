function powerGridMaintenance(c, connections, queries) {
    const parent = Array.from({length: c + 1}, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    for (const [a, b] of connections) {
        const ra = find(a), rb = find(b);
        if (ra !== rb) parent[ra] = rb;
    }
    const members = Array.from({length: c + 1}, () => []);
    for (let s = 1; s <= c; s++) {
        const root = find(s);
        members[root].push(s);
    }
    const ptr = new Array(c + 1).fill(0);
    const online = new Array(c + 1).fill(true);
    const out = [];
    for (const [t, x] of queries) {
        if (t === 2) {
            online[x] = false;
            continue;
        }
        if (online[x]) {
            out.push(x);
            continue;
        }
        const r = find(x);
        const group = members[r];
        while (ptr[r] < group.length && !online[group[ptr[r]]]) ptr[r]++;
        const answer = ptr[r] < group.length ? group[ptr[r]] : -1;
        out.push(answer);
    }
    return out;
}
