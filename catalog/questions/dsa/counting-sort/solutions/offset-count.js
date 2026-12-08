function countingSort(arr) {
    let lo = Infinity, hi = -Infinity;
    for (const x of arr) { if (x < lo) lo = x; if (x > hi) hi = x; }
    const counts = new Array(hi - lo + 1).fill(0);
    for (const x of arr) counts[x - lo]++;
    const out = [];
    for (let i = 0; i < counts.length; i++)
        for (let c = 0; c < counts[i]; c++) out.push(i + lo);
    return out;
}
