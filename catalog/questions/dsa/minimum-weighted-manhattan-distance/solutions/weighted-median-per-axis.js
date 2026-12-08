function minTotalCost(xs, ys, num_people) {
    return axisCost(xs, num_people) + axisCost(ys, num_people);
}

function axisCost(coords, weights) {
    const pairs = coords.map((c, i) => [c, weights[i]]).sort((a, b) => a[0] - b[0]);
    const total = weights.reduce((s, w) => s + w, 0);
    let running = 0;
    let best = pairs[0][0];
    for (const [c, w] of pairs) {
        running += w;
        if (2 * running >= total) {
            best = c;
            break;
        }
    }
    let cost = 0;
    for (const [c, w] of pairs) cost += w * Math.abs(c - best);
    return cost;
}
