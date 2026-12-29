function minTotalCost(xs, ys, num_people) {
    const total = num_people.reduce((sum, weight) => sum + weight, 0);
    const x_pairs = xs.map((x, i) => [x, num_people[i]]).sort((a, b) => a[0] - b[0]);
    const y_pairs = ys.map((y, i) => [y, num_people[i]]).sort((a, b) => a[0] - b[0]);
    const spot = [];
    for (const pairs of [x_pairs, y_pairs]) {
        let behind = 0;
        for (const [coord, weight] of pairs) {
            behind += weight; // the weight at or before this coordinate
            const ahead = total - behind; // the weight after it
            // One step further would cost `behind` more and save `ahead`.
            if (behind >= ahead) {
                spot.push(coord);
                break;
            }
        }
    }
    const [best_x, best_y] = spot;
    let cost = 0;
    for (let i = 0; i < xs.length; i++) {
        const across = Math.abs(xs[i] - best_x);
        const down = Math.abs(ys[i] - best_y);
        const distance = across + down;
        const piece = num_people[i] * distance;
        cost += piece;
    }
    return cost;
}
