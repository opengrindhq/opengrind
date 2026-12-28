function minRescueMoves(height, width, towerRow, towerCol, startRow, startCol, peopleRow, peopleCol) {
    let total = 0;
    let bestExtra = Infinity;
    for (let i = 0; i < peopleRow.length; i++) {
        const r = peopleRow[i], c = peopleCol[i];
        const toTower = Math.abs(r - towerRow) + Math.abs(c - towerCol);
        const fromStart = Math.abs(r - startRow) + Math.abs(c - startCol);
        const roundTrip = 2 * toTower;
        total += roundTrip;
        // What it costs to fetch this person first: the walk out begins at the start cell.
        const extra = fromStart - toTower;
        bestExtra = Math.min(bestExtra, extra);
    }
    return total + bestExtra;
}
