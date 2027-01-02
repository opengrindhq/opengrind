function maxEqualPackages(itemCosts) {
    const n = itemCosts.length;
    let top = 0;
    for (const cost of itemCosts) top = Math.max(top, cost);
    let best = 0;
    for (let target = 0; target <= 2 * top; target++) {
        const packageOf = new Array(n).fill(0); // 0 means the item is in no package yet
        let packages = 0;
        for (let i = 0; i < n; i++) {
            if (packageOf[i] > 0 || itemCosts[i] > target) continue;
            if (itemCosts[i] === target) {
                packages++;
                packageOf[i] = packages;
                continue;
            }
            for (let j = i + 1; j < n; j++) {
                // an item that costs the whole total is a package alone
                if (packageOf[j] === 0 && itemCosts[j] !== target && itemCosts[i] + itemCosts[j] === target) {
                    packages++;
                    packageOf[i] = packages;
                    packageOf[j] = packages;
                    break;
                }
            }
        }
        best = Math.max(best, packages);
    }
    return best;
}
