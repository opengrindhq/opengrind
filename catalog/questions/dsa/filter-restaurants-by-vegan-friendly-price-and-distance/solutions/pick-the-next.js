function filterRestaurants(restaurants, veganFriendly, maxPrice, maxDistance) {
    const kept = [];
    for (const r of restaurants) {
        const veganOk = veganFriendly === 0 || r[2] === 1;
        if (veganOk && r[3] <= maxPrice && r[4] <= maxDistance) kept.push(r);
    }

    const ids = [];
    const taken = new Array(kept.length).fill(false);
    while (ids.length < kept.length) {
        let best = -1;
        for (let i = 0; i < kept.length; i++) {
            if (taken[i]) continue;
            if (best === -1 || kept[i][1] > kept[best][1] ||
                (kept[i][1] === kept[best][1] && kept[i][0] > kept[best][0])) best = i;
        }
        taken[best] = true;
        const pick = kept[best];
        ids.push(pick[0]);
    }
    return ids;
}
