function maxPotholesFixed(road, budget) {
    const runs = road.split('.').filter(r => r.length > 0).map(r => r.length).sort((a, b) => b - a);
    let total = 0, left = budget;
    for (const length of runs) {
        if (left >= length + 1) {
            total += length;
            left -= length + 1;
        } else {
            if (left >= 2) total += left - 1;
            break;
        }
    }
    return total;
}
