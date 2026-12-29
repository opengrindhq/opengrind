function maxRemovalScore(s) {
    const n = s.length;
    const full = 1 << n;
    const size = new Array(full).fill(0);
    const pal = new Array(full).fill(false);
    for (let mask = 1; mask < full; mask++) {
        let chars = '';
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) chars += s[i];
        }
        size[mask] = chars.length;
        pal[mask] = chars === chars.split('').reverse().join('');
    }
    const best = new Array(full).fill(0);
    for (let mask = 1; mask < full; mask++) {
        const low = mask & -mask;  // the first letter still here: some piece has to take it
        const rest = mask ^ low;
        let result = 0;
        let sub = rest;
        while (true) {
            const piece = sub | low;
            const left = mask ^ piece;
            if (pal[piece]) {
                const total = size[piece] * size[piece] + best[left];
                result = Math.max(result, total);
            }
            if (sub === 0) break;
            sub = (sub - 1) & rest;
        }
        best[mask] = result;
    }
    return best[full - 1];
}
