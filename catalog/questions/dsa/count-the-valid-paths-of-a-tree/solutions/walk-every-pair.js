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
    let total = 0;
    for (let a = 1; a <= n; a++) {
        // primes[b]: how many primes lie on the path from a to b, both ends included. -1: not reached yet.
        const primes = new Array(n + 1).fill(-1);
        primes[a] = prime[a] ? 1 : 0;
        const pending = [a];
        while (pending.length) {
            const u = pending.pop();
            for (const w of adj[u]) {
                if (primes[w] === -1) {
                    primes[w] = primes[u] + (prime[w] ? 1 : 0);
                    pending.push(w);
                }
            }
        }
        // Count each pair once, from the smaller end.
        const ends = [];
        for (let b = a + 1; b <= n; b++) {
            if (primes[b] === 1) ends.push(b);
        }
        total += ends.length;
    }
    return total;
}
