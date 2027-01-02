function maxYSum(x, y) {
    const best = new Map(); // x-value -> largest y seen with it
    for (let i = 0; i < x.length; i++) {
        const key = x[i], value = y[i];
        const old = best.get(key);
        if (old === undefined || value > old) best.set(key, value);
    }

    if (best.size < 3) return -1;
    const values = [...best.values()].sort((a, b) => b - a);
    let total = 0;
    for (let rank = 0; rank < 3; rank++) total += values[rank];
    return total;
}
