function countVehicles(vehicles, wheels) {
    const four = (wheels - 2 * vehicles) / 2;
    return [vehicles - four, four];
}
