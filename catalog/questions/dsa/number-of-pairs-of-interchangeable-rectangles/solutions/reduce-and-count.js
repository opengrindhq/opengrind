function interchangeableRectangles(rectangles) {
    const seen = new Map();
    let total = 0;
    for (const [width, height] of rectangles) {
        let a = width, b = height;
        while (b !== 0) {
            [a, b] = [b, a % b];
        }
        const key = (width / a) * 200001 + (height / a);
        const before = seen.get(key) || 0;
        total += before;
        seen.set(key, before + 1);
    }
    return total;
}
