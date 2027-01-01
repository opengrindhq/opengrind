function findPermutationDifference(s, t) {
    const position = new Map();
    for (let k = 0; k < t.length; k++) {
        const letter = t[k];
        position.set(letter, k);
    }
    let total = 0;
    for (let i = 0; i < s.length; i++) {
        const j = position.get(s[i]);
        const gap = Math.abs(i - j);
        total += gap;
    }
    return total;
}
