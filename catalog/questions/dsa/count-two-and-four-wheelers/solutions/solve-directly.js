function countVehicles(vehicles, wheels) {
    const extra = wheels - 2 * vehicles;
    const four = extra / 2;
    const two = vehicles - four;
    return [two, four];
}
