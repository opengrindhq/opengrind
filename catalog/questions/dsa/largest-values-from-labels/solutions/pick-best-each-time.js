function largestValsFromLabels(values, labels, numWanted, useLimit) {
    let allowed = values.map((_, i) => i);
    const used = new Map();
    let total = 0;
    let picked = 0;
    while (allowed.length > 0 && picked < numWanted) {
        let best = allowed[0];
        for (const i of allowed) {
            if (values[i] > values[best]) best = i;
        }
        const value = values[best];
        const label = labels[best];
        allowed = allowed.filter((i) => i !== best);
        const count = (used.get(label) || 0) + 1;
        used.set(label, count);
        total += value;
        picked++;
        if (count === useLimit) {
            allowed = allowed.filter((i) => labels[i] !== label);
        }
    }
    return total;
}
