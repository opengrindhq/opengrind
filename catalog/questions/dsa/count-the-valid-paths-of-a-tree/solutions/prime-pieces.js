/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number}
 */
function countPaths(n, edges) {
    const prime = new Array(n + 1).fill(true);
    prime[0] = false;
    prime[1] = false;
    for (let i = 2; i * i <= n; i++) {
        if (prime[i]) {
            for (let j = i * i; j <= n; j += i) prime[j] = false;
        }
    }
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    // Label each piece of non-prime nodes and record its size.
    const comp = new Array(n + 1).fill(-1);
    const sizes = [];
    for (let s = 1; s <= n; s++) {
        if (prime[s] || comp[s] !== -1) continue;
        const id = sizes.length;
        comp[s] = id;
        const pending = [s];
        let size = 0;
        while (pending.length) {
            const u = pending.pop();
            size++;
            for (const w of adj[u]) {
                if (!prime[w] && comp[w] === -1) {
                    comp[w] = id;
                    pending.push(w);
                }
            }
        }
        sizes.push(size);
    }
    let total = 0;
    for (let p = 1; p <= n; p++) {
        if (!prime[p]) continue;
        let s = 0, squares = 0;
        for (const w of adj[p]) {
            if (prime[w]) continue;
            const size = sizes[comp[w]];
            s += size;
            squares += size * size;
        }
        total += s + (s * s - squares) / 2;
    }
    return total;
}
