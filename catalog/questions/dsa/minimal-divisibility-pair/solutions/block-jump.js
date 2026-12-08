function minDivisibleSum(a, b) {
    const top = Math.max(a, b);
    let best = -1;
    let s = a;
    while (s <= top) {
        const t = Math.floor((b - 1) / s);
        const end = t === 0 ? top : Math.min(top, Math.floor((b - 1) / t));
        const y = (t + 1) * s - b;
        const total = (s - a) + y;
        if (best < 0 || total < best) best = total;
        s = end + 1;
    }
    return best;
}
