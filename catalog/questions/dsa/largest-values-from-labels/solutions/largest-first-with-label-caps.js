function largestValsFromLabels(values, labels, numWanted, useLimit) {
    const order = values.map((value, i) => i).sort((a, b) => values[b] - values[a]);
    const used = new Map();
    let total = 0;
    let picked = 0;
    for (const i of order) {
        if (picked === numWanted) break;
        const value = values[i];
        const label = labels[i];
        const count = used.get(label) || 0;
        if (count < useLimit) {
            used.set(label, count + 1);
            total += value;
            picked++;
        }
    }
    return total;
}
