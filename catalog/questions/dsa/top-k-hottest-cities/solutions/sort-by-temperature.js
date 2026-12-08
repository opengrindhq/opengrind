function hottestCities(names, temps, k) {
    const order = temps.map((_, i) => i);
    order.sort((a, b) => temps[b] - temps[a]);
    return order.slice(0, k).map(i => names[i]);
}
