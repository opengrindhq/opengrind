function sumPathMexP(parent, values) {
    const PRIMES = [2, 3, 5, 7];
    const n = values.length;
    const bitOf = (x) => {
        let m = 0;
        for (let i = 0; i < 4; i++) if (x % PRIMES[i] === 0) m |= 1 << i;
        return m;
    };
    const mexOf = (mask) => {
        for (let i = 0; i < 4; i++) if (((mask >> i) & 1) === 0) return PRIMES[i];
        return 11;
    };
    const children = Array.from({ length: n }, () => []);
    let root = 0;
    for (let node = 0; node < n; node++) {
        if (parent[node] < 0) root = node;
        else children[parent[node]].push(node);
    }
    const bit = values.map((x) => bitOf(x));
    const order = [root];
    for (let k = 0; k < order.length; k++) {
        for (const c of children[order[k]]) order.push(c);
    }
    const down = Array.from({ length: n }, () => new Array(16).fill(0));
    for (let k = n - 1; k >= 0; k--) {
        const u = order[k];
        down[u][bit[u]] += 1;
        for (const c of children[u]) {
            for (let m = 0; m < 16; m++) down[u][m | bit[u]] += down[c][m];
        }
    }
    const out = Array.from({ length: n }, () => new Array(16).fill(0));
    for (const p of order) {
        const kids = children[p];
        const total = new Array(16).fill(0);
        for (const c of kids) {
            for (let m = 0; m < 16; m++) total[m] += down[c][m];
        }
        for (const c of kids) {
            const bc = bit[c], bp = bit[p];
            out[c][bc | bp] += 1;
            for (let m = 0; m < 16; m++) {
                out[c][bc | m] += out[p][m];
                out[c][bc | bp | m] += total[m] - down[c][m];
            }
        }
    }
    const res = [];
    for (let u = 0; u < n; u++) {
        let s = 0;
        for (let m = 0; m < 16; m++) s += (down[u][m] + out[u][m]) * mexOf(m);
        res.push(s);
    }
    return res;
}
