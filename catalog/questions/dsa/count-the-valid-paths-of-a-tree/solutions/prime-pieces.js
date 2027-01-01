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
    // Give each piece of non-prime nodes a number and keep its nodes.
    const pieceOf = new Array(n + 1).fill(-1);
    const pieces = [];
    for (let s = 1; s <= n; s++) {
        if (prime[s] || pieceOf[s] !== -1) continue;
        const piece = pieces.length;
        pieceOf[s] = piece;
        const pending = [s];
        const members = [];
        while (pending.length) {
            const u = pending.pop();
            members.push(u);
            for (const w of adj[u]) {
                if (!prime[w] && pieceOf[w] === -1) {
                    pieceOf[w] = piece;
                    pending.push(w);
                }
            }
        }
        pieces.push(members);
    }
    let total = 0;
    for (let p = 1; p <= n; p++) {
        if (!prime[p]) continue;
        let before = 0; // nodes in the pieces of p already counted
        for (const w of adj[p]) {
            const size = prime[w] ? 0 : pieces[pieceOf[w]].length;
            // Each node of this piece pairs with p itself and with every node counted before.
            const partners = 1 + before;
            const added = size * partners;
            total += added;
            before += size;
        }
    }
    return total;
}
