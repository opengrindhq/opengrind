function maxLengthBetweenEqualCharacters(s) {
    const first = new Map();
    let best = -1;
    for (let i = 0; i < s.length; i++) {
        if (first.has(s[i])) best = Math.max(best, i - first.get(s[i]) - 1);
        else first.set(s[i], i);
    }
    return best;
}
