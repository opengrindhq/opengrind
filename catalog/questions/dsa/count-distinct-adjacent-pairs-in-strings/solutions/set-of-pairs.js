function countAdjacentPairs(strings) {
    return strings.map(s => {
        const pairs = new Set();
        for (let i = 0; i + 1 < s.length; i++) {
            pairs.add(s.slice(i, i + 2));
        }
        return pairs.size;
    });
}
