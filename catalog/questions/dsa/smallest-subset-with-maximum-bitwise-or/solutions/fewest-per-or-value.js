function minSubsetForMaxOr(arr) {
    let total = 0;
    for (const v of arr) total |= v;
    let size = 1;
    while (size <= total) size <<= 1;
    const inf = arr.length + 1;
    const best = new Array(size).fill(inf);
    best[0] = 0;
    for (const v of new Set(arr)) {
        if (v === 0) continue;
        const prev = best.slice();
        for (let mask = 0; mask < size; mask++) {
            const nm = mask | v;
            if (prev[mask] + 1 < best[nm]) best[nm] = prev[mask] + 1;
        }
    }
    return best[total];
}
