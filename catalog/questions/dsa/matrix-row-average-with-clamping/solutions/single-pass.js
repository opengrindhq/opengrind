function fittestRows(oxygen) {
    let best = -1;
    const rows = [];
    for (let i = 0; i < oxygen.length; i++) {
        let total = 0;
        for (const v of oxygen[i]) {
            if (v >= 1 && v <= 100) total += v;
        }
        const avg = Math.floor((total + 1) / 3);
        if (avg > best) {
            best = avg;
            rows.length = 0;
            rows.push(i);
        } else if (avg === best) {
            rows.push(i);
        }
    }
    return best < 70 ? [] : rows;
}
