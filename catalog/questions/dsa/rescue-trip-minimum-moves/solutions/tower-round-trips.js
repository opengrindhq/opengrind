function minRescueMoves(height, width, towerRow, towerCol, startRow, startCol, peopleRow, peopleCol) {
    let total = 0;
    let bestExtra = Infinity;
    for (let i = 0; i < peopleRow.length; i++) {
        const toTower = Math.abs(peopleRow[i] - towerRow) + Math.abs(peopleCol[i] - towerCol);
        const fromStart = Math.abs(peopleRow[i] - startRow) + Math.abs(peopleCol[i] - startCol);
        total += 2 * toTower;
        bestExtra = Math.min(bestExtra, fromStart - toTower);
    }
    return total + bestExtra;
}
