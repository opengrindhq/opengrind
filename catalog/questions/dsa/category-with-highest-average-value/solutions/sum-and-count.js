function categoryHighestAverage(categories, values) {
    const totals = new Map(); // category -> [total, number of rows], in order of first appearance
    for (let i = 0; i < categories.length; i++) {
        const name = categories[i];
        const [oldTotal, oldCount] = totals.get(name) || [0, 0];
        totals.set(name, [oldTotal + values[i], oldCount + 1]);
    }
    let best = categories[0];
    let [bestTotal, bestCount] = totals.get(best);
    for (const [rival, [rivalTotal, rivalCount]] of totals) {
        // rivalTotal / rivalCount > bestTotal / bestCount, without dividing
        const rivalScaled = rivalTotal * bestCount;
        const bestScaled = bestTotal * rivalCount;
        if (rivalScaled > bestScaled) {
            best = rival;
            bestTotal = rivalTotal;
            bestCount = rivalCount;
        }
    }
    return best;
}
