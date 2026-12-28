/**
 * @param {number[]} balls
 * @return {number}
 */
function getProbability(balls) {
    const k = balls.length;
    let total = 0;
    for (const count of balls) total += count;
    const n = total / 2;

    const binom = Array.from({ length: total + 1 }, () => new Array(total + 1).fill(0));
    for (let a = 0; a <= total; a++) {
        binom[a][0] = 1;
        for (let b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
    }

    const emptyTable = () => Array.from({ length: n + 1 }, () =>
        Array.from({ length: k + 1 }, () => new Array(k + 1).fill(0)));

    // ways[taken][d1][d2]: ways to put `taken` balls in box one so far, with d1 colors in box one and d2 in box two.
    let ways = emptyTable();
    ways[0][0][0] = 1;
    for (const count of balls) {
        const nxt = emptyTable();
        for (let taken = 0; taken <= n; taken++) {
            for (let d1 = 0; d1 <= k; d1++) {
                for (let d2 = 0; d2 <= k; d2++) {
                    const w = ways[taken][d1][d2];
                    if (w === 0) continue;
                    for (let c = 0; c <= count && taken + c <= n; c++) {
                        const picks = binom[count][c];
                        const added = w * picks;
                        const nd1 = d1 + (c > 0 ? 1 : 0);
                        const nd2 = d2 + (count - c > 0 ? 1 : 0);
                        nxt[taken + c][nd1][nd2] += added;
                    }
                }
            }
        }
        ways = nxt;
    }

    let same = 0;
    for (let d = 0; d <= k; d++) same += ways[n][d][d];
    return same / binom[total][n];
}
