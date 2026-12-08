function minAbsorbedEnergy(first, second) {
    const a = [...first].sort((x, y) => x - y);
    const b = [...second].sort((x, y) => x - y);
    let total = 0;
    for (let i = 0; i < a.length; i++) {
        total += Math.abs(a[i] - b[i]);
    }
    return total;
}
