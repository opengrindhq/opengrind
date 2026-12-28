const PRIMES = [2, 3, 5, 7];

function covered(value) {
    // Bit i is set when PRIMES[i] divides the value.
    let s = 0;
    for (let i = 0; i < 4; i++) if (value % PRIMES[i] === 0) s |= 1 << i;
    return s;
}

function smallestMissing(s) {
    for (let i = 0; i < 4; i++) if (((s >> i) & 1) === 0) return PRIMES[i];
    return 11;
}

function sumPathMexP(parent, values) {
    const n = values.length;
    const children = Array.from({ length: n }, () => []);
    let root = 0;
    for (let node = 0; node < n; node++) {
        if (parent[node] < 0) root = node;
        else children[parent[node]].push(node);
    }
    const cover = values.map(covered);
    const order = [root];
    for (const node of order) {
        for (const child of children[node]) order.push(child);
    }

    // down[u][s]: nodes v in u's subtree whose path from u covers exactly the primes in set s
    const down = Array.from({ length: n }, () => new Array(16).fill(0));
    for (let k = n - 1; k >= 0; k--) {
        const u = order[k];
        down[u][cover[u]] += 1;
        for (const child of children[u]) {
            for (let s = 0; s < 16; s++) down[u][s | cover[u]] += down[child][s];
        }
    }

    // out[c][s]: nodes v outside c's subtree whose path from c covers exactly set s
    const out = Array.from({ length: n }, () => new Array(16).fill(0));
    for (const p of order) {
        const below = new Array(16).fill(0);
        for (const child of children[p]) {
            for (let s = 0; s < 16; s++) below[s] += down[child][s];
        }
        for (const c of children[p]) {
            // rest[s]: the same count from p, for every node outside c's subtree
            const rest = out[p].slice();
            rest[cover[p]] += 1;
            for (let s = 0; s < 16; s++) rest[s | cover[p]] += below[s] - down[c][s];
            for (let s = 0; s < 16; s++) out[c][s | cover[c]] += rest[s];
        }
    }

    const answer = [];
    for (let node = 0; node < n; node++) {
        let total = 0;
        for (let s = 0; s < 16; s++) total += (down[node][s] + out[node][s]) * smallestMissing(s);
        answer.push(total);
    }
    return answer;
}
