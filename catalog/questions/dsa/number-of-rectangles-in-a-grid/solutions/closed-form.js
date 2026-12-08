function countRectangles(rows, cols) {
    const horizontal = (rows + 1) * rows / 2;
    const vertical = (cols + 1) * cols / 2;
    return horizontal * vertical;
}
