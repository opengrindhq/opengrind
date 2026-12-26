function findLucky(arr) {
    const freq = new Map();
    for (const x of arr) {
        const count = (freq.get(x) || 0) + 1;
        freq.set(x, count);
    }
    let best = -1;
    for (const [value, count] of freq) {
        if (value === count && value > best) best = value;
    }
    return best;
}
