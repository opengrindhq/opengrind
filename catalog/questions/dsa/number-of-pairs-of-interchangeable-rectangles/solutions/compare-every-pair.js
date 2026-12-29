function interchangeableRectangles(rectangles) {
    const n = rectangles.length;
    let total = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const [w1, h1] = rectangles[i];
            const [w2, h2] = rectangles[j];
            // w1 / h1 === w2 / h2, with both sides multiplied by h1 * h2.
            const p = w1 * h2;
            const q = w2 * h1;
            if (p === q) {
                total += 1;
            }
        }
    }
    return total;
}
