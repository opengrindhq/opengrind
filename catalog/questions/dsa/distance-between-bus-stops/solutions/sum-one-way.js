function distanceBetweenBusStops(distance, start, destination) {
    const low = Math.min(start, destination), high = Math.max(start, destination);
    let oneWay = 0, total = 0;
    distance.forEach((road, i) => {
        total += road;
        if (i >= low && i < high) oneWay += road;
    });
    const otherWay = total - oneWay;
    return Math.min(oneWay, otherWay);
}
