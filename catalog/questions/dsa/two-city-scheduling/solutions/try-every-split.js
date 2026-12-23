function twoCitySchedCost(costs) {
    const people = costs.length;
    const n = people / 2;
    let best = Infinity;
    // Every way to choose the n candidates who fly to city A, starting with the first n.
    const to_a = Array.from({ length: n }, (_, i) => i);
    while (true) {
        const chosen = new Set(to_a);
        let fares_a = 0, fares_b = 0;
        for (let i = 0; i < people; i++) {
            if (chosen.has(i)) fares_a += costs[i][0];
            else fares_b += costs[i][1];
        }
        const total = fares_a + fares_b;
        if (total < best) best = total;
        // The next choice: raise the last position that still can go up, and restart the ones after it.
        let k = n - 1;
        while (k >= 0 && to_a[k] === people - n + k) k--;
        if (k < 0) return best;
        to_a[k]++;
        for (let j = k + 1; j < n; j++) to_a[j] = to_a[j - 1] + 1;
    }
}
