function minSubsetDifference(arr) {
    let total = 0;
    for (const x of arr) total += x;
    const can = new Array(total + 1).fill(false);
    can[0] = true;
    for (const x of arr) {
        for (let s = total; s >= x; s--) {
            if (can[s - x]) can[s] = true;
        }
    }
    let best = total;
    for (let s = 0; s <= Math.floor(total / 2); s++) {
        if (can[s]) best = Math.min(best, total - 2 * s);
    }
    return best;
}
