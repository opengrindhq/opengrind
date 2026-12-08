function countGoodRectangles(rectangles) {
    let best = 0, count = 0;
    for (const [length, width] of rectangles) {
        const side = Math.min(length, width);
        if (side > best) {
            best = side;
            count = 1;
        } else if (side === best) {
            count++;
        }
    }
    return count;
}
