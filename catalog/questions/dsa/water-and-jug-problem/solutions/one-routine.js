function canMeasureWater(x, y, target) {
    let inX = 0, inY = 0;
    let total = 0;
    while (total < x + y) {
        if (inX === 0) {
            inX = x;  // jug x is empty: fill it
        } else {
            inY = 0;  // water was left in jug x, so jug y is full: empty it
        }
        total = inX + inY;
        if (total === target) return true;
        const poured = Math.min(inX, y - inY);
        inX -= poured;
        inY += poured;
    }
    return false;
}
