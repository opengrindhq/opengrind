function minSubsetForMaxOr(arr) {
    // OR-ing in one more number never removes a bit, so the largest OR takes every number.
    let total = 0;
    for (const x of arr) total |= x;
    let size = 1;
    while (size <= total) size <<= 1;
    const inf = Infinity;
    // best[mask] is the fewest numbers whose OR is exactly mask.
    const best = new Array(size).fill(inf);
    best[0] = 0;
    for (const v of new Set(arr)) {
        if (v === 0) continue;
        const prev = best.slice();
        for (let mask = 0; mask < size; mask++) {
            const joined = mask | v;
            if (prev[mask] + 1 < best[joined]) best[joined] = prev[mask] + 1;
        }
    }
    return best[total];
}
