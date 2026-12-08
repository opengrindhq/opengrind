function minHours(distance, battery) {
    const INF = Infinity;
    const m = distance;
    const grid = () => Array.from({length: m + 1}, () => new Array(m + 1).fill(INF));
    // layer[r][c]: least total drop so far, with a walking run of r and c charges made.
    let layer = grid();
    layer[0][0] = 0;
    for (let step = 0; step < m; step++) {
        // A charge ends the run: move each state to run 0 with one more charge.
        for (let c = 0; c < m; c++) {
            let best = INF;
            for (let r = 0; r <= m; r++) best = Math.min(best, layer[r][c]);
            layer[0][c + 1] = Math.min(layer[0][c + 1], best);
        }
        const nxt = grid();
        for (let r = 0; r <= m; r++) {
            for (let c = 0; c <= m; c++) {
                const s = layer[r][c];
                // The next walk drops the battery by r; the battery must stay at 0 or more.
                if (s < INF && battery + c - s >= r) {
                    nxt[r + 1][c] = Math.min(nxt[r + 1][c], s + r);
                }
            }
        }
        layer = nxt;
    }
    let fewest = INF;
    for (let r = 0; r <= m; r++)
        for (let c = 0; c <= m; c++)
            if (layer[r][c] < INF) fewest = Math.min(fewest, c);
    return m + fewest;
}
