// The six ways to colour a pair: [colour of the left house, colour of the right house], never the same.
const WAYS = [[0, 1], [0, 2], [1, 0], [1, 2], [2, 0], [2, 1]];

/**
 * @param {number} n
 * @param {number[][]} cost
 * @return {number}
 */
function minCost(n, cost) {
    // best[way]: the least total so far when the newest pair is coloured that way. Start with the outer pair.
    let best = WAYS.map(([left, right]) => cost[0][left] + cost[n - 1][right]);
    for (let i = 1; i < n / 2; i++) {
        const j = n - 1 - i;
        const previous = best;
        best = [];
        for (let way = 0; way < 6; way++) {
            const [left, right] = WAYS[way];
            const paint = cost[i][left] + cost[j][right];
            // House i - 1 can't share house i's colour, and house j + 1 can't share house j's.
            let cheapest = Infinity;
            for (let w = 0; w < 6; w++)
                if (WAYS[w][0] !== left && WAYS[w][1] !== right) cheapest = Math.min(cheapest, previous[w]);
            const total = paint + cheapest;
            best.push(total);
        }
    }
    const answer = Math.min(...best);
    return answer;
}
