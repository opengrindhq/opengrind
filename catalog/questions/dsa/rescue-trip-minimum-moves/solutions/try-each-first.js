function minRescueMoves(height, width, towerRow, towerCol, startRow, startCol, peopleRow, peopleCol) {
    let best = Infinity;
    for (let first = 0; first < peopleRow.length; first++) {
        const r = peopleRow[first], c = peopleCol[first];
        // Only the first trip walks out from the start cell.
        const out = Math.abs(r - startRow) + Math.abs(c - startCol);
        const back = Math.abs(r - towerRow) + Math.abs(c - towerCol);
        const firstTrip = out + back;
        const trips = [];
        for (let i = 0; i < peopleRow.length; i++) {
            const toTower = Math.abs(peopleRow[i] - towerRow) + Math.abs(peopleCol[i] - towerCol);
            trips.push(i === first ? firstTrip : 2 * toTower);
        }
        const walked = trips.reduce((sum, trip) => sum + trip, 0);
        best = Math.min(best, walked);
    }
    return best;
}
