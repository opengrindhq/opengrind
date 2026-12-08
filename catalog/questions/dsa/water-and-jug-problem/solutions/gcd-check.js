function canMeasureWater(x, y, target) {
    if (target > x + y) return false;
    let a = x, b = y;
    while (b !== 0) {
        const t = a % b;
        a = b;
        b = t;
    }
    return target % a === 0;
}
