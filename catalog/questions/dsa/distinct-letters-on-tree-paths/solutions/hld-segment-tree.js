/**
 * @param {number} n
 * @param {string} letters
 * @param {number[][]} edges
 * @param {number[][]} ops
 * @return {number}
 */
function distinctLettersOnPaths(n, letters, edges, ops) {
    const MOD = 1000000007;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const parent = new Array(n).fill(-1);
    const depth = new Array(n).fill(0);
    const size = new Array(n).fill(1);
    const heavy = new Array(n).fill(-1);
    const head = new Array(n).fill(0);
    const pos = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    const order = [];
    seen[0] = true;
    let stack = [0];
    while (stack.length) {
        const u = stack.pop();
        order.push(u);
        for (const w of adj[u]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = u;
                depth[w] = depth[u] + 1;
                stack.push(w);
            }
        }
    }
    for (let i = n - 1; i >= 0; i--) {
        const u = order[i];
        if (parent[u] >= 0) size[parent[u]] += size[u];
    }
    for (let u = 0; u < n; u++) {
        const p = parent[u];
        if (p >= 0 && (heavy[p] === -1 || size[u] > size[heavy[p]])) heavy[p] = u;
    }
    let counter = 0;
    stack = [0];
    while (stack.length) {
        const top = stack.pop();
        for (let u = top; u !== -1; u = heavy[u]) {
            head[u] = top;
            pos[u] = counter++;
            for (const w of adj[u]) {
                if (w !== parent[u] && w !== heavy[u]) stack.push(w);
            }
        }
    }
    const tree = new Array(2 * n).fill(0);
    for (let u = 0; u < n; u++) tree[n + pos[u]] = 1 << (letters.charCodeAt(u) - 97);
    for (let i = n - 1; i > 0; i--) tree[i] = tree[2 * i] | tree[2 * i + 1];
    const rangeOr = (l, r) => {
        let res = 0;
        l += n;
        r += n + 1;
        while (l < r) {
            if (l & 1) res |= tree[l++];
            if (r & 1) res |= tree[--r];
            l >>= 1;
            r >>= 1;
        }
        return res;
    };
    let total = 0, power = 1;
    for (const [type, a, b] of ops) {
        if (type === 1) {
            let i = n + pos[a];
            tree[i] = 1 << b;
            for (i >>= 1; i > 0; i >>= 1) tree[i] = tree[2 * i] | tree[2 * i + 1];
        } else {
            power = power * 3 % MOD;
            let res = 0, u = a, v = b;
            while (head[u] !== head[v]) {
                if (depth[head[u]] < depth[head[v]]) {
                    const t = u;
                    u = v;
                    v = t;
                }
                res |= rangeOr(pos[head[u]], pos[u]);
                u = parent[head[u]];
            }
            if (depth[u] > depth[v]) {
                const t = u;
                u = v;
                v = t;
            }
            res |= rangeOr(pos[u], pos[v]);
            let c = 0;
            for (let m = res; m; m &= m - 1) c++;
            total = (total + c * power) % MOD;
        }
    }
    return total;
}
