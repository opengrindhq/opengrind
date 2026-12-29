function minDivisibleSum(a, b) {
    const top = Math.max(a, b);
    let best = -1;
    let newA = a;
    while (newA <= top) {
        const copies = Math.floor((b - 1) / newA) + 1;
        // the last new a that still needs this many copies
        const last = copies === 1 ? top : Math.min(top, Math.floor((b - 1) / (copies - 1)));
        const reach = copies * newA;
        const x = newA - a;
        const y = reach - b;
        const total = x + y;
        if (best < 0 || total < best) best = total;
        newA = last + 1;
    }
    return best;
}
