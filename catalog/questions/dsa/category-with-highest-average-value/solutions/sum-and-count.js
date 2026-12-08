function categoryHighestAverage(categories, values) {
    const totals = new Map();
    for (let i = 0; i < categories.length; i++) {
        const t = totals.get(categories[i]) || [0, 0];
        t[0] += values[i];
        t[1] += 1;
        totals.set(categories[i], t);
    }
    let best = null, bestSum = 0, bestCount = 1;
    for (const [cat, [s, c]] of totals) {
        if (best === null || s * bestCount > bestSum * c) {
            best = cat;
            bestSum = s;
            bestCount = c;
        }
    }
    return best;
}
