function maxXorSubset(arr) {
    const basis = new Array(31).fill(0);
    for (let x of arr) {
        for (let bit = 30; bit >= 0; bit--) {
            if (((x >> bit) & 1) === 0) continue;
            if (basis[bit] === 0) {
                basis[bit] = x;
                break;
            }
            x ^= basis[bit];
        }
    }
    let best = 0;
    for (let bit = 30; bit >= 0; bit--) {
        if (basis[bit] !== 0 && (best ^ basis[bit]) > best) best ^= basis[bit];
    }
    return best;
}
