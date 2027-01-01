function countVehicles(vehicles, wheels) {
    // Every try splits the same number of vehicles, with one more four-wheeler each time.
    for (let four = 0; four <= vehicles; four++) {
        const two = vehicles - four;
        const counted = 2 * two + 4 * four;
        if (counted === wheels) return [two, four];
    }
    return [];
}
