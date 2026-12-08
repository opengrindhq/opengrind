/**
 * @param {number} n
 * @param {number[][]} cost
 * @return {number}
 */
function minCost(n, cost) {
    // State a * 3 + b: colour a on the left house of the pair, colour b on the right house, a != b.
    let best = new Array(9).fill(Infinity);
    for (let a = 0; a < 3; a++)
        for (let b = 0; b < 3; b++)
            if (a !== b) best[a * 3 + b] = cost[0][a] + cost[n - 1][b];
    for (let i = 1; i < n / 2; i++) {
        const j = n - 1 - i;
        const next = new Array(9).fill(Infinity);
        for (let a = 0; a < 3; a++)
            for (let b = 0; b < 3; b++) {
                if (a === b) continue;
                let cheapest = Infinity;
                for (let pa = 0; pa < 3; pa++)
                    for (let pb = 0; pb < 3; pb++)
                        if (pa !== pb && pa !== a && pb !== b) cheapest = Math.min(cheapest, best[pa * 3 + pb]);
                next[a * 3 + b] = cheapest + cost[i][a] + cost[j][b];
            }
        best = next;
    }
    let answer = Infinity;
    for (let a = 0; a < 3; a++)
        for (let b = 0; b < 3; b++)
            if (a !== b) answer = Math.min(answer, best[a * 3 + b]);
    return answer;
}
