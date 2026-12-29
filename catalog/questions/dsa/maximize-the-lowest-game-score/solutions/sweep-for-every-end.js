function maxScore(points, m) {
    const n = points.length;
    if (m < n) return 0;  // too few moves to land on every cell

    const fits = (target, end) => {
        // the straight walk: right to the last cell, then back to the end
        const straight = 2 * n - 1 - end;
        const walk = points.map((_, i) => (i < end || i === n - 1 ? 1 : 2));
        // landings each cell needs: the target divided by its points, rounded up
        const need = points.map((p) => Math.floor((target + p - 1) / p));
        const lands = walk.slice();
        let bounces = 0;
        for (let i = 0; i < n; i++) {
            if (lands[i] < need[i]) {
                const short = need[i] - lands[i];
                // every cell to the left is settled, so bounce with the right neighbour if there is one
                const partner = i < n - 1 ? i + 1 : i - 1;
                lands[i] += short;
                lands[partner] += short;
                bounces += short;
                const moves = straight + 2 * bounces;
                if (moves > m) return false;
            }
        }
        return straight + 2 * bounces <= m;
    };

    let best = Math.min(...points);  // walking straight across once already gives this
    while (true) {
        const target = best + 1;
        let found = false;
        for (let end = n - 1; end >= 0; end--) {
            if (fits(target, end)) {
                found = true;
                break;
            }
        }
        if (!found) return best;
        best = target;
    }
}
