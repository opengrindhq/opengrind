function findPermutationDifference(s, t) {
    const position = new Map();
    for (let j = 0; j < t.length; j++) {
        position.set(t[j], j);
    }
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const j = position.get(s[i]);
        const gap = Math.abs(i - j);
        total += gap;
    }
    return total;
}
