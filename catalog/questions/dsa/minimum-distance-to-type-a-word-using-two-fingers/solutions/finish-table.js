function minimumDistance(word) {
    const FREE = 26;
    const gap = Array.from({ length: 27 }, () => new Array(27).fill(0));
    for (let a = 0; a < 26; a++)
        for (let b = 0; b < 26; b++)
            gap[a][b] = Math.abs(Math.floor(a / 6) - Math.floor(b / 6)) + Math.abs(a % 6 - b % 6);
    let best = Array.from({ length: 27 }, () => new Array(27).fill(0));
    for (let i = word.length - 1; i >= 1; i--) {
        const c = word.charCodeAt(i) - 65;
        const next = Array.from({ length: 27 }, () => new Array(27).fill(0));
        for (let last = 0; last < 27; last++)
            for (let other = 0; other < 27; other++)
                next[last][other] = Math.min(gap[last][c] + best[c][other], gap[other][c] + best[c][last]);
        best = next;
    }
    return best[word.charCodeAt(0) - 65][FREE];
}
