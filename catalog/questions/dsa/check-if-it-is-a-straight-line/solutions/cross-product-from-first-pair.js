function checkStraightLine(coordinates) {
    const [x0, y0] = coordinates[0];
    const [x1, y1] = coordinates[1];
    const dx = x1 - x0, dy = y1 - y0;
    for (let i = 2; i < coordinates.length; i++) {
        const [x, y] = coordinates[i];
        const across = x - x0, up = y - y0;
        // Repeat this point's step dx times and the first step across times.
        // Both walks then go equally far across, so on one line they end equally high.
        const height = dx * up;
        const needed = dy * across;
        if (height !== needed) {
            return false;
        }
    }
    return true;
}
