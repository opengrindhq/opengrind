function minDivisibleSum(a, b) {
    let best = -1;
    for (let newA = a; newA <= Math.max(a, b); newA++) {
        const copies = Math.floor((b - 1) / newA) + 1;
        const reach = copies * newA;
        const x = newA - a;
        const y = reach - b;
        const total = x + y;
        if (best < 0 || total < best) best = total;
    }
    return best;
}
