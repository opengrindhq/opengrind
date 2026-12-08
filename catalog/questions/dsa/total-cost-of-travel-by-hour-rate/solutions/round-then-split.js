function travelCost(r1, r2, n, x) {
    const hours = Math.floor((x + 59) / 60);
    if (hours <= n) return hours * r1;
    return n * r1 + (hours - n) * r2;
}
