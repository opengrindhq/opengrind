function maximumLength(s) {
    // For each letter, the three longest blocks seen so far, longest first.
    const top = Array.from({ length: 26 }, () => [0, 0, 0]);
    const n = s.length;
    for (let i = 0; i < n;) {
        let j = i;
        while (j < n && s[j] === s[i]) j++;
        let len = j - i;
        const t = top[s.charCodeAt(i) - 97];
        for (let p = 0; p < 3; p++) {
            if (len > t[p]) {
                [t[p], len] = [len, t[p]];
            }
        }
        i = j;
    }
    let best = -1;
    for (const t of top) {
        for (const k of [t[0] - 2, Math.min(t[0] - 1, t[1]), t[2]]) {
            if (k >= 1) best = Math.max(best, k);
        }
    }
    return best;
}
