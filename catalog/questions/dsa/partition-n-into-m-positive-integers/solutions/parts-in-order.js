function partitionIntoParts(n, m) {
    const result = [];
    const current = [];
    function build(remaining, partsLeft, smallest) {
        if (partsLeft === 0) {
            if (remaining === 0) {
                const way = current.slice();
                result.push(way);
            }
            return;
        }
        // The next part is the smallest of the parts left, so it is at most an even share of what remains.
        const share = Math.floor(remaining / partsLeft);
        for (let p = smallest; p <= share; p++) {
            current.push(p);
            build(remaining - p, partsLeft - 1, p);
            current.pop();
        }
    }
    build(n, m, 1);
    return result;
}
