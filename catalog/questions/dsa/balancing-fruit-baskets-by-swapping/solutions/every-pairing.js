function minCost(basket1, basket2) {
    const count1 = new Map(), count2 = new Map();
    for (const cost of basket1) count1.set(cost, (count1.get(cost) || 0) + 1);
    for (const cost of basket2) count2.set(cost, (count2.get(cost) || 0) + 1);
    const fromFirst = [], order = [];
    let cheapest = Infinity;
    for (const cost of new Set([...count1.keys(), ...count2.keys()])) {
        const inFirst = count1.get(cost) || 0, inSecond = count2.get(cost) || 0;
        if ((inFirst + inSecond) % 2 !== 0) return -1;
        const half = (inFirst + inSecond) / 2;
        for (let t = half; t < inFirst; t++) fromFirst.push(cost);
        for (let t = half; t < inSecond; t++) order.push(cost);
        cheapest = Math.min(cheapest, cost);
    }
    const detour = 2 * cheapest;
    let best = Infinity;

    // Puts each fruit still free at position `at`, then arranges the rest.
    function arrange(at) {
        if (at === order.length) {
            let total = 0;
            for (let i = 0; i < at; i++) total += Math.min(fromFirst[i], order[i], detour);
            best = Math.min(best, total);
            return;
        }
        for (let j = at; j < order.length; j++) {
            [order[at], order[j]] = [order[j], order[at]];
            arrange(at + 1);
            [order[at], order[j]] = [order[j], order[at]];
        }
    }
    arrange(0);
    return best;
}
