function findPermutationDifference(s, t) {
    const position = new Map();
    for (let i = 0; i < t.length; i++) {
        position.set(t[i], i);
    }
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        total += Math.abs(i - position.get(s[i]));
    }
    return total;
}
