function countAdjacentPairs(strings) {
    return strings.map(s => {
        const pairs = new Set(); // a new set for each string
        for (let i = 0; i + 1 < s.length; i++) {
            const pair = s.slice(i, i + 2);
            pairs.add(pair); // a repeat changes nothing
        }
        return pairs.size;
    });
}
