function countRectangles(rows, cols) {
    let total = 0;
    for (let h = 1; h <= rows; h++) {
        for (let w = 1; w <= cols; w++) {
            const down = rows - h + 1;
            const across = cols - w + 1;
            const places = down * across;
            total += places;
        }
    }
    return total;
}
