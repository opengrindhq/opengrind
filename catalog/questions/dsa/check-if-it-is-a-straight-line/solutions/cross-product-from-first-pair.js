function checkStraightLine(coordinates) {
    const [x0, y0] = coordinates[0];
    const [x1, y1] = coordinates[1];
    const dx = x1 - x0, dy = y1 - y0;
    for (let i = 2; i < coordinates.length; i++) {
        const [x, y] = coordinates[i];
        // The step to this point must match the step to the second point: their cross product is zero.
        if (dx * (y - y0) !== dy * (x - x0)) {
            return false;
        }
    }
    return true;
}
