function canMeasureWater(x, y, target) {
    if (target > x + y) return false;
    let a = x, b = y;
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    const over = target % a;
    return over === 0;
}
