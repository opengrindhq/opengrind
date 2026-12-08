function minCars(people, capacities) {
    const sorted = [...capacities].sort((a, b) => b - a);
    let cars = 0, seated = 0;
    for (const cap of sorted) {
        if (seated >= people) break;
        seated += cap;
        cars++;
    }
    return cars;
}
