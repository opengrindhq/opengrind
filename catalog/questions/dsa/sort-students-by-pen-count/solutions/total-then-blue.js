function sortPairs(pairs) {
    return pairs.sort((a, b) => {
        const ta = a[0] + a[1], tb = b[0] + b[1];
        if (ta !== tb) return ta - tb;
        return b[0] - a[0];
    });
}
