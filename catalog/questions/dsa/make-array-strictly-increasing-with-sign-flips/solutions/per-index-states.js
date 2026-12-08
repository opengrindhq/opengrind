function minMoves(a) {
    const options = (x) => [[0, 0], [-x, 1], [x, 1]];
    let prev = options(a[0]);
    for (let i = 1; i < a.length; i++) {
        const cur = [];
        for (const [value, cost] of options(a[i])) {
            let cheapest = -1;
            for (const [pv, pc] of prev) {
                if (pv < value && (cheapest < 0 || pc < cheapest)) cheapest = pc;
            }
            if (cheapest >= 0) cur.push([value, cheapest + cost]);
        }
        if (cur.length === 0) return -1;
        prev = cur;
    }
    return Math.min(...prev.map(([, c]) => c));
}
