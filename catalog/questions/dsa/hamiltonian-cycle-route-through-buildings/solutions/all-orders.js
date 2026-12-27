function hamiltonianRoute(xs, ys, adjacent) {
    const n = xs.length;
    // The head sits at both ends. Only the buildings between them change order.
    const cycle = new Array(n + 1).fill(0);
    const used = new Array(n).fill(false);

    // Fill the order from `spot` on, lowest building first. Check the roads once the order is full.
    function place(spot) {
        if (spot === n) {
            let driven = 0;
            while (driven < n && adjacent[cycle[driven]][cycle[driven + 1]] === 1) driven++;
            return driven === n;
        }
        for (let building = 1; building < n; building++) {
            if (used[building]) continue;
            used[building] = true;
            cycle[spot] = building;
            if (place(spot + 1)) return true;
            used[building] = false;
        }
        return false;
    }

    if (!place(1)) return [[-1]];
    return cycle.map(i => [xs[i], ys[i]]);
}
