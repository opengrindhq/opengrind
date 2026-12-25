/**
 * @param {number[]} houses
 * @param {number[][]} cost
 * @param {number} m
 * @param {number} n
 * @param {number} target
 * @return {number}
 */
function minCost(houses, cost, m, n, target) {
    const INF = Infinity;
    const price = (i, colour) => {
        if (houses[i] === 0) return cost[i][colour - 1];
        return houses[i] === colour ? 0 : INF;
    };
    const table = () => Array.from({ length: n + 1 }, () => new Array(target + 1).fill(INF));
    // before[c][k]: the least total up to the house before, which has colour c, with exactly k neighborhoods.
    // Row 0 and column 0 are never reached, so they stay at INF.
    let before = table();
    for (let c = 1; c <= n; c++) before[c][1] = price(0, c);
    for (let i = 1; i < m; i++) {
        const now = table();
        for (let k = 1; k <= target; k++) {
            // With one neighborhood fewer: the cheapest colour, and the cheapest of the other colours.
            let cheapest = 1;
            for (let d = 2; d <= n; d++) {
                if (before[d][k - 1] < before[cheapest][k - 1]) cheapest = d;
            }
            let second = 0;
            for (let d = 1; d <= n; d++) {
                if (d !== cheapest && before[d][k - 1] < before[second][k - 1]) second = d;
            }
            for (let c = 1; c <= n; c++) {
                const paid = price(i, c);
                const join = before[c][k];  // same colour as the house before: the count stays
                const other = c === cheapest ? second : cheapest;
                const start = before[other][k - 1];  // another colour: this house adds one to the count
                if (paid === INF || Math.min(join, start) === INF) continue;
                now[c][k] = paid + Math.min(join, start);
            }
        }
        before = now;
    }
    let answer = INF;
    for (let c = 1; c <= n; c++) answer = Math.min(answer, before[c][target]);
    return answer === INF ? -1 : answer;
}
