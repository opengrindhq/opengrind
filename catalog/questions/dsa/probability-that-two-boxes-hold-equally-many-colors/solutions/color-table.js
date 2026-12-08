/**
 * @param {number[]} balls
 * @return {number}
 */
function getProbability(balls) {
    const k = balls.length;
    let total = 0;
    for (const b of balls) total += b;
    const n = total / 2;

    const binom = Array.from({ length: total + 1 }, () => new Array(total + 1).fill(0));
    for (let a = 0; a <= total; a++) {
        binom[a][0] = 1;
        for (let b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
    }

    const emptyTable = () => Array.from({ length: n + 1 }, () =>
        Array.from({ length: k + 1 }, () => new Array(k + 1).fill(0)));

    // ways[taken][colors in box one][colors in box two]
    let ways = emptyTable();
    ways[0][0][0] = 1;
    for (const b of balls) {
        const next = emptyTable();
        for (let taken = 0; taken <= n; taken++) {
            for (let d1 = 0; d1 <= k; d1++) {
                for (let d2 = 0; d2 <= k; d2++) {
                    const w = ways[taken][d1][d2];
                    if (w === 0) continue;
                    for (let c = 0; c <= b && taken + c <= n; c++) {
                        const nd1 = d1 + (c > 0 ? 1 : 0);
                        const nd2 = d2 + (b - c > 0 ? 1 : 0);
                        next[taken + c][nd1][nd2] += w * binom[b][c];
                    }
                }
            }
        }
        ways = next;
    }

    let same = 0;
    for (let d = 0; d <= k; d++) same += ways[n][d][d];
    return same / binom[total][n];
}
