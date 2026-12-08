function modPow(base, exp, mod) {
    let result = 1n;
    base %= mod;
    while (exp > 0n) {
        if (exp & 1n) result = result * base % mod;
        base = base * base % mod;
        exp >>= 1n;
    }
    return result;
}

function rankMod(matrix, P) {
    const n = matrix.length, m = matrix[0].length;
    const a = matrix.map(row => row.map(x => ((BigInt(x) % P) + P) % P));
    let rank = 0;
    for (let col = 0; col < m && rank < n; col++) {
        let pivot = -1;
        for (let r = rank; r < n; r++) {
            if (a[r][col] !== 0n) { pivot = r; break; }
        }
        if (pivot < 0) continue;
        [a[rank], a[pivot]] = [a[pivot], a[rank]];
        const inv = modPow(a[rank][col], P - 2n, P);
        for (let r = rank + 1; r < n; r++) {
            if (a[r][col] === 0n) continue;
            const f = a[r][col] * inv % P;
            for (let c = col; c < m; c++) {
                a[r][c] = ((a[r][c] - f * a[rank][c]) % P + P) % P;
            }
        }
        rank++;
    }
    return rank;
}

/**
 * @param {number[][]} matrix
 * @return {number}
 */
function matrixRank(matrix) {
    return Math.max(rankMod(matrix, 1000000007n), rankMod(matrix, 998244353n));
}
