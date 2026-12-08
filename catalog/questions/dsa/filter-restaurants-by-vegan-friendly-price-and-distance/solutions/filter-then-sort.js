function filterRestaurants(restaurants, veganFriendly, maxPrice, maxDistance) {
    const kept = restaurants.filter(r =>
        (veganFriendly === 0 || r[2] === 1) && r[3] <= maxPrice && r[4] <= maxDistance);
    kept.sort((a, b) => (a[1] !== b[1] ? b[1] - a[1] : b[0] - a[0]));
    return kept.map(r => r[0]);
}
