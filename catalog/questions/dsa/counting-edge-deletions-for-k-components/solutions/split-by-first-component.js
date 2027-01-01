/**
 * @param {number} n
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function countEdgeDeletions(n, k, m) {
    const mod = BigInt(m);
    const binom = Array.from({length: n + 1}, () => new Array(n + 1).fill(0n));
    for (let i = 0; i <= n; i++) {
        binom[i][0] = 1n % mod;
        for (let j = 1; j <= i; j++) {
            binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % mod;
        }
    }
    // graphs[size]: all graphs on size vertices, connected or not
    const graphs = [];
    for (let size = 0; size <= n; size++) {
        graphs.push(powMod(2n, BigInt(size * (size - 1) / 2), mod));
    }
    const conn = connectedCounts(n, mod, binom, graphs);
    // ways[size][pieces]: graphs on size vertices in exactly that many pieces
    const ways = Array.from({length: n + 1}, () => new Array(k + 1).fill(0n));
    ways[0][0] = 1n % mod;
    for (let size = 1; size <= n; size++) {
        for (let pieces = 1; pieces <= Math.min(k, size); pieces++) {
            // splits[piece]: graphs where vertex 1's piece has that many vertices
            const splits = new Array(size + 1).fill(0n);
            for (let piece = 1; piece <= size; piece++) {
                const others = size - piece;
                const choose = binom[size - 1][piece - 1];
                splits[piece] = choose * conn[piece] % mod * ways[others][pieces - 1] % mod;
            }
            let total = 0n;
            for (const split of splits) {
                total += split;
            }
            ways[size][pieces] = total % mod;
        }
    }
    let answer = ways[n][k];
    if (k === 1) {
        answer = (answer - 1n + mod) % mod;
    }
    return Number(answer);
}

function connectedCounts(n, mod, binom, graphs) {
    // conn[size]: connected graphs on size vertices
    const conn = new Array(n + 1).fill(0n);
    for (let size = 1; size <= n; size++) {
        let left = graphs[size];
        // take away the graphs where vertex 1's piece misses someone
        for (let piece = 1; piece < size; piece++) {
            const others = size - piece;
            const choose = binom[size - 1][piece - 1];
            const split = choose * conn[piece] % mod * graphs[others] % mod;
            left = (left - split + mod) % mod;
        }
        conn[size] = left;
    }
    return conn;
}

function powMod(base, exp, mod) {
    let result = 1n % mod;
    base %= mod;
    while (exp > 0n) {
        if (exp & 1n) {
            result = result * base % mod;
        }
        base = base * base % mod;
        exp >>= 1n;
    }
    return result;
}
