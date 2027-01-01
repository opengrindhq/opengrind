function countGoodRectangles(rectangles) {
    const sides = [];
    for (const [length, width] of rectangles) {
        const side = Math.min(length, width);
        sides.push(side);
    }
    const best = Math.max(...sides);
    let count = 0;
    for (const side of sides) {
        if (side === best) {
            count++;
        }
    }
    return count;
}
