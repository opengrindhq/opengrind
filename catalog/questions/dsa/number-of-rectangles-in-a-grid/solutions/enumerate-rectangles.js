function countRectangles(rows, cols) {
    let total = 0;
    for (let bottom = 0; bottom < rows; bottom++) {
        for (let top = bottom + 1; top <= rows; top++) {
            for (let left = 0; left < cols; left++) {
                for (let right = left + 1; right <= cols; right++) {
                    total += 1;
                }
            }
        }
    }
    return total;
}
