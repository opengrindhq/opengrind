function connectTwoGroups(cost) {
    const rows = cost.length, cols = cost[0].length;
    // cheapest[j]: the least price of any link to second-group point j
    const cheapest = cost[0].map((_, j) => Math.min(...cost.map((row) => row[j])));
    const picks = new Array(rows).fill(0);
    let best = Infinity;

    function pick(i, paid) {
        if (i === rows) {
            // a second-group point that nobody picked takes its own cheapest link
            let extra = 0;
            for (let j = 0; j < cols; j++) {
                if (!picks.includes(j)) extra += cheapest[j];
            }
            const total = paid + extra;
            best = Math.min(best, total);
            return;
        }
        for (let j = 0; j < cols; j++) {
            picks[i] = j;
            pick(i + 1, paid + cost[i][j]);
        }
    }

    pick(0, 0);
    return best;
}
