function minTotalCost(xs, ys, num_people) {
    const x_places = [...new Set(xs)].sort((a, b) => a - b);
    const y_places = [...new Set(ys)].sort((a, b) => a - b);
    let best = Infinity;
    for (const y of y_places) {
        for (const x of x_places) {
            // What standing at (x, y) costs: the part paid along x, then the part paid along y.
            let x_part = 0;
            let y_part = 0;
            for (let i = 0; i < xs.length; i++) {
                x_part += num_people[i] * Math.abs(xs[i] - x);
                y_part += num_people[i] * Math.abs(ys[i] - y);
            }
            const total = x_part + y_part;
            if (total < best) best = total;
        }
    }
    return best;
}
