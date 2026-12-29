function bestDishType(dishes) {
    const kinds = [...new Set(dishes)].sort((a, b) => a - b);

    let best = -1, bestPicks = 0;
    // Smaller types come first, so a later type must do strictly better to win.
    for (const kind of kinds) {
        const picked = new Array(dishes.length).fill(0);
        let picks = 0;
        for (let i = 0; i < dishes.length; i++) {
            // Pick this dish unless its left neighbour was just picked.
            if (dishes[i] === kind && (i === 0 || picked[i - 1] === 0)) {
                picked[i] = 1;
                picks++;
            }
        }
        if (picks > bestPicks) {
            best = kind;
            bestPicks = picks;
        }
    }
    return best;
}
