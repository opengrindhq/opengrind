function maxLengthBetweenEqualCharacters(s) {
    let best = -1;
    for (let i = 0; i < s.length; i++) {
        for (let j = i + 1; j < s.length; j++) {
            if (s[i] === s[j]) {
                const gap = j - i - 1;
                best = Math.max(best, gap);
            }
        }
    }
    return best;
}
