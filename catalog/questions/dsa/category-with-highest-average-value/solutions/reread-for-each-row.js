function categoryHighestAverage(categories, values) {
    let best = "";
    let bestTotal = 0, bestCount = 0;
    for (const name of categories) {
        let total = 0, count = 0;
        for (let j = 0; j < categories.length; j++) {
            if (categories[j] === name) {
                total += values[j];
                count += 1;
            }
        }
        // total / count > bestTotal / bestCount, without dividing
        const mine = total * bestCount;
        const theirs = bestTotal * count;
        if (bestCount === 0 || mine > theirs) {
            best = name;
            bestTotal = total;
            bestCount = count;
        }
    }
    return best;
}
