function bestDishType(dishes) {
    const counts = new Map();
    let run = 0;
    for (let i = 0; i < dishes.length; i++) {
        run = (i > 0 && dishes[i - 1] === dishes[i]) ? run + 1 : 1;
        if (run % 2 === 1) counts.set(dishes[i], (counts.get(dishes[i]) || 0) + 1);
    }
    let best = -1, bestCount = -1;
    for (const [d, c] of counts) {
        if (c > bestCount || (c === bestCount && d < best)) {
            best = d;
            bestCount = c;
        }
    }
    return best;
}
