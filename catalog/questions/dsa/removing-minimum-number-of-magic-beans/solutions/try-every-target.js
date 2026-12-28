function minimumRemoval(beans) {
    let best = beans.reduce((sum, b) => sum + b, 0);
    for (const target of new Set(beans)) {
        // Bags below the target are emptied; bags above it are trimmed down to it.
        let emptied = 0, trimmed = 0;
        for (const b of beans) {
            if (b < target) emptied += b;
            else trimmed += b - target;
        }
        const cost = emptied + trimmed;
        best = Math.min(best, cost);
    }
    return best;
}
