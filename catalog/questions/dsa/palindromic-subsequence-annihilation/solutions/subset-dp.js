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
        const low = mask & -mask;
        const rest = mask ^ low;
        let result = 0;
        let sub = rest;
        while (true) {
            const piece = sub | low;
            if (pal[piece]) {
                result = Math.max(result, size[piece] * size[piece] + best[mask ^ piece]);
            }
            if (sub === 0) break;
            sub = (sub - 1) & rest;
        }
        best[mask] = result;
    }
    return best[full - 1];
}
