function greatestProductPair(arr) {
    const count = new Map();
    for (const v of arr) count.set(v, (count.get(v) || 0) + 1);
    const values = [...count.keys()].sort((p, q) => q - p);
    for (const x of values) {
        for (let a = 1; a * a <= x; a++) {
            if (x % a !== 0) continue;
            const b = x / a;
            if (a === b) {
                if ((count.get(a) || 0) >= 2) return x;
            } else if (count.has(a) && count.has(b)) {
                return x;
            }
        }
    }
    return -1;
}
