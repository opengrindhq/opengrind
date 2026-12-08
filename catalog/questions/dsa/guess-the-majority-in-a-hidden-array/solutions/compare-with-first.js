function guessMajority(reader) {
    const n = reader.length();
    let same = 1;
    let other = -1;
    for (let i = 1; i < n; i++) {
        // Three indices that are neither 0 nor i, so the two queries differ only in index 0 versus index i.
        const trio = (i <= 4 ? [1, 2, 3, 4] : [1, 2, 3]).filter((j) => j !== i);
        const withRef = [...trio, 0].sort((p, q) => p - q);
        const withI = [...trio, i].sort((p, q) => p - q);
        if (reader.query(...withRef) === reader.query(...withI)) {
            same++;
        } else if (other < 0) {
            other = i;
        }
    }
    if (2 * same > n) return 0;
    if (2 * (n - same) > n) return other;
    return -1;
}
