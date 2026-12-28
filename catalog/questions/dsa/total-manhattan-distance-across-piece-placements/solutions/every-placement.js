/**
 * @param {number} m
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function distanceSum(m, n, k) {
    const MOD = 1000000007;
    const cells = m * n;
    const chosen = Array.from({ length: k }, (_, i) => i);
    let total = 0;
    while (true) {
        // Cell number c is in row floor(c / n) and column c % n.
        let added = 0;
        for (let i = 0; i < k; i++) {
            for (let j = i + 1; j < k; j++) {
                const first = chosen[i], second = chosen[j];
                const rowsApart = Math.abs(Math.floor(first / n) - Math.floor(second / n));
                const columnsApart = Math.abs((first % n) - (second % n));
                added += rowsApart + columnsApart;
            }
        }
        total = (total + added) % MOD;

        // Next placement: move the last piece that can still move, and pack the later ones behind it.
        let piece = k - 1;
        while (piece >= 0 && chosen[piece] === cells - k + piece) piece--;
        if (piece < 0) return total;
        chosen[piece]++;
        for (let later = piece + 1; later < k; later++) chosen[later] = chosen[later - 1] + 1;
    }
}
