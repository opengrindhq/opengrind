function maxOnesMatrix(width, height, n, limit) {
    // The first extraRows rows of an n by n tile fit in the grid once more than its other rows. Columns work the same way.
    const tilesDown = Math.floor(height / n), extraRows = height % n;
    const moreDown = tilesDown + 1;
    const tilesAcross = Math.floor(width / n), extraCols = width % n;
    const moreAcross = tilesAcross + 1;
    // Each group: how many copies its places have in the grid, and how many places of the tile it holds.
    const groups = [
        [moreDown * moreAcross, extraRows * extraCols],
        [moreDown * tilesAcross, extraRows * (n - extraCols)],
        [tilesDown * moreAcross, (n - extraRows) * extraCols],
        [tilesDown * tilesAcross, (n - extraRows) * (n - extraCols)]
    ];
    groups.sort((x, y) => y[0] - x[0]);
    let total = 0, left = limit;
    for (const [copies, count] of groups) {
        const take = Math.min(count, left);
        const gain = take * copies;
        total += gain;
        left -= take;
    }
    return total;
}
