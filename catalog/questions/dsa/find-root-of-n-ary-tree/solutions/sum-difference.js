function findRoot(encoded) {
    let total = 0;
    let i = 0;
    while (i < encoded.length) {
        total += encoded[i];
        const count = encoded[i + 1];
        for (let j = 0; j < count; j++) {
            total -= encoded[i + 2 + j];
        }
        i += 2 + count;
    }
    return total;
}
