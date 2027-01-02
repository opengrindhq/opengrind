function maxEqualPackages(itemCosts) {
    const counts = new Map();
    let top = 0;
    for (const cost of itemCosts) {
        counts.set(cost, (counts.get(cost) || 0) + 1);
        top = Math.max(top, cost);
    }
    let best = 0;
    for (let target = 0; target <= 2 * top; target++) {
        let packages = 0;
        for (const [cost, copies] of counts) {
            const partner = target - cost;
            let made;
            if (cost === target) made = copies; // each one is a package alone
            else if (cost === 0 || partner < cost || !counts.has(partner)) continue; // no pair here, or counted from its smaller cost
            else if (partner === cost) made = Math.floor(copies / 2);
            else made = Math.min(copies, counts.get(partner));
            packages += made;
        }
        best = Math.max(best, packages);
    }
    return best;
}
