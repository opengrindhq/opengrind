function maxCoins(heroes, monsters, coins) {
    const m = monsters.length;
    const order = [...Array(m).keys()].sort((a, b) => monsters[a] - monsters[b]);
    const powers = order.map(i => monsters[i]);
    const totals = [0];
    for (const i of order) totals.push(totals[totals.length - 1] + coins[i]);
    return heroes.map(h => {
        let lo = 0, hi = m;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (powers[mid] <= h) lo = mid + 1; else hi = mid;
        }
        return totals[lo];
    });
}
