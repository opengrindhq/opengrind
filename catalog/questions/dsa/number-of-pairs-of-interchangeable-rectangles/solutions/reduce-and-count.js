function interchangeableRectangles(rectangles) {
    const seen = new Map();
    let total = 0;
    for (const [width, height] of rectangles) {
        let a = width, b = height;
        while (b !== 0) {
            [a, b] = [b, a % b];
        }
        const side = a; // the largest whole number that divides both
        const across = width / side;
        const down = height / side;
        // Both numbers packed into one; down is always below 200001.
        const key = across * 200001 + down;
        const before = seen.get(key) || 0;
        total += before;
        seen.set(key, before + 1);
    }
    return total;
}
