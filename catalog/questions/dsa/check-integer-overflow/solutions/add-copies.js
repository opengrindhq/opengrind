function multiplyOverflows(a, b) {
    const low = -2147483648, top = 2147483647;
    if (a === 0 || b === 0) return false;
    // Only low times 1 fits.
    if (a === low || b === low) return a !== 1 && b !== 1;
    const count = Math.min(Math.abs(a), Math.abs(b)), size = Math.max(Math.abs(a), Math.abs(b));
    let total = 0;
    if ((a < 0) === (b < 0)) {
        for (let copy = 1; copy <= count; copy++) {
            const room = top - total;
            if (size > room) return true;
            total += size;
        }
    } else {
        for (let copy = 1; copy <= count; copy++) {
            const room = low - total;
            if (-size < room) return true;
            total -= size;
        }
    }
    return false;
}
