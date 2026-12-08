function canEat(candiesCount, queries) {
    const prefix = [0];
    for (const c of candiesCount) {
        prefix.push(prefix[prefix.length - 1] + c);
    }
    return queries.map(([favoriteType, favoriteDay, dailyCap]) => {
        const first = prefix[favoriteType];
        const last = prefix[favoriteType + 1] - 1;
        return favoriteDay <= last && first <= (favoriteDay + 1) * dailyCap - 1;
    });
}
