function countBuses(stops) {
    const n = stops.length;
    const counts = stops.slice();
    for (let i = 1; i <= n; i++) {
        const here = counts[i - 1];
        for (let m = 2 * i; m <= n; m += i) counts[m - 1] -= here;
    }
    return counts;
}
