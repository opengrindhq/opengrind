function countRectangles(rectangles, points) {
    const result = [];
    for (const [x, y] of points) {
        let count = 0;
        for (const [length, height] of rectangles) {
            if (x <= length && y <= height) count++;
        }
        result.push(count);
    }
    return result;
}
