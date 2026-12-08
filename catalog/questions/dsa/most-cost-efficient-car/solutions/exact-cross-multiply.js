function mostCostEfficientCar(petrol, diesel) {
    const [pa, ma, ka, fa, da] = petrol;
    const [pb, mb, kb, fb, db] = diesel;
    const totalA = (pa + 6 * ma) * ka + 6 * da * fa;
    const totalB = (pb + 6 * mb) * kb + 6 * db * fb;
    const left = totalA * kb;
    const right = totalB * ka;
    if (left < right) return 0;
    if (left > right) return 1;
    return -1;
}
