function countingSort(arr) {
    let lo = Infinity, hi = -Infinity;
    for (const x of arr) { if (x < lo) lo = x; if (x > hi) hi = x; }
    const counts = new Array(hi - lo + 1).fill(0);  // one counter for every value from lo to hi
    for (const x of arr) {
        const slot = x - lo;  // the smallest value lands in slot 0
        counts[slot]++;
    }
    const out = [];
    for (let i = 0; i < counts.length; i++) {
        const copies = counts[i];
        const value = i + lo;  // the shift undone
        for (let c = 0; c < copies; c++) out.push(value);
    }
    return out;
}
