function minMoves(a) {
    const unreachable = Infinity;
    const options = (x) => [[-x, 1], [0, 0], [x, 1]];
    // Each pair is a value the latest index can end on, with the fewest moves that get there.
    let prev = options(a[0]);
    for (let i = 1; i < a.length; i++) {
        const cur = [];
        for (const [value, cost] of options(a[i])) {
            let cheapest = unreachable;
            for (const [end, spent] of prev) {
                if (end < value && spent < cheapest) cheapest = spent;
            }
            const moves = cheapest + cost;
            if (moves < unreachable) cur.push([value, moves]);
        }
        if (cur.length === 0) return -1;
        prev = cur;
    }
    return Math.min(...prev.map(([, moves]) => moves));
}
