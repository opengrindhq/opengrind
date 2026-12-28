function earliestFullBloom(plantTime, growTime) {
    const order = plantTime.map((_, i) => i);
    order.sort((x, y) => growTime[y] - growTime[x]);
    let day = 0, best = 0;
    for (const i of order) {
        day += plantTime[i];
        const bloom = day + growTime[i];
        best = Math.max(best, bloom);
    }
    return best;
}
