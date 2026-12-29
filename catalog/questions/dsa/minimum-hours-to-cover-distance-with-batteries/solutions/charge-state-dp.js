function minHours(distance, battery) {
    const INF = Infinity;
    const m = distance;
    const grid = () => Array.from({length: m + 1}, () => new Array(m + 1).fill(INF));
    // Every charge adds one unit, so c charges leave budget[c] units to spend in all.
    const budget = Array.from({length: m + 1}, (_, c) => battery + c);
    // layer[r][c]: least total drop so far, when the current run has r walks and c charges were made.
    let layer = grid();
    layer[0][0] = 0;
    for (let mile = 1; mile <= m; mile++) {
        // A charge ends the run: the least drop of each column goes to run 0, one column on.
        const rested = layer[0].slice();
        for (let c = 0; c < m; c++) {
            let least = INF;
            for (let r = 0; r <= m; r++) least = Math.min(least, layer[r][c]);
            rested[c + 1] = Math.min(rested[c + 1], rested[c], least);
        }
        layer[0] = rested;
        // Walk the mile: a run of r drops the battery by r, and becomes a run of r + 1.
        const nxt = grid();
        for (let r = 0; r < m; r++) {
            for (let c = 0; c <= m; c++) {
                const total = layer[r][c] + r;
                if (total <= budget[c]) nxt[r + 1][c] = total;
            }
        }
        layer = nxt;
    }
    let fewest = m;
    for (let r = 0; r <= m; r++) {
        for (let c = 0; c <= m; c++) {
            if (layer[r][c] < INF) fewest = Math.min(fewest, c);
        }
    }
    return m + fewest;
}
