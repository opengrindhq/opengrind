function minDominoRotations(tops, bottoms) {
    let best = -1;
    for (const x of [tops[0], bottoms[0]]) {
        let feasible = true;
        let topTurns = 0;
        let bottomTurns = 0;
        for (let i = 0; i < tops.length; i++) {
            if (tops[i] !== x && bottoms[i] !== x) {
                feasible = false;
                break;
            }
            if (tops[i] !== x) topTurns++;
            if (bottoms[i] !== x) bottomTurns++;
        }
        if (feasible) {
            const cost = Math.min(topTurns, bottomTurns);
            if (best === -1 || cost < best) best = cost;
        }
    }
    return best;
}
