function hottestCities(names, temps, k) {
    // The positions, hottest city first. A position leads to both lists.
    const order = temps.map((_, i) => i);
    order.sort((a, b) => temps[b] - temps[a]);
    const result = [];
    for (const city of order.slice(0, k)) {
        result.push(names[city]);
    }
    return result;
}
