function longestSortedSubstring(s) {
    let x = 0, y = 0, best = 0;
    for (let i = 0; i < s.length; i += 2) {
        const a = s[i], b = s[i + 1];
        if (a === b) {
            if (a === '0') {
                x += 2;
                y = 0;
            } else {
                y = Math.max(x, y) + 2;
                x = 0;
            }
        } else {
            best = Math.max(best, Math.max(x, y) + 1);
            const nx = 1, ny = x + 2;
            x = nx;
            y = ny;
        }
        best = Math.max(best, x, y);
    }
    return best;
}
