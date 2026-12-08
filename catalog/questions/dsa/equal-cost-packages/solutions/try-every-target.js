function maxEqualPackages(itemCosts) {
    const counts = new Map();
    let top = 0;
    for (const cost of itemCosts) {
        counts.set(cost, (counts.get(cost) || 0) + 1);
        top = Math.max(top, cost);
    }
    let best = 0;
    for (let target = 0; target <= 2 * top; target++) {
        let packages = counts.get(target) || 0;
        for (const [x, cx] of counts) {
            const y = target - x;
            if (x > y || x === target || y === target) continue;
            if (x === y) packages += Math.floor(cx / 2);
            else packages += Math.min(cx, counts.get(y) || 0);
        }
        best = Math.max(best, packages);
    }
    return best;
}
