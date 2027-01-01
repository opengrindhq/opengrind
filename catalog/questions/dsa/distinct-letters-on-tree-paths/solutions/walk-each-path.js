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
    const names = letters.split('');
    let total = 0, power = 1;
    for (const [kind, a, b] of ops) {
        if (kind === 1) {
            names[a] = String.fromCharCode(97 + b);
            continue;
        }
        const parent = new Array(n).fill(-1);
        parent[a] = a;
        const queue = [a];
        for (const x of queue) {
            for (const w of adj[x]) {
                if (parent[w] === -1) {
                    parent[w] = x;
                    queue.push(w);
                }
            }
        }
        let x = b;
        const path = [x];
        while (x !== a) {
            x = parent[x];
            path.push(x);
        }
        const found = new Set(path.map((node) => names[node]));
        const count = found.size;
        power = power * 3 % MOD;
        total = (total + count * power) % MOD;
    }
    return total;
}
