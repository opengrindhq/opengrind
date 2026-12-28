function findRoot(encoded) {
    let total = 0;
    let i = 0;
    while (i < encoded.length) {
        const value = encoded[i];
        const count = encoded[i + 1];
        total += value;
        // Each child reference cancels one node value; the root's value is never cancelled.
        for (let j = i + 2; j < i + 2 + count; j++) {
            const child = encoded[j];
            total -= child;
        }
        i += 2 + count;
    }
    return total;
}
