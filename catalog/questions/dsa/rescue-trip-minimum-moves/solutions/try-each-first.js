function minRescueMoves(height, width, towerRow, towerCol, startRow, startCol, peopleRow, peopleCol) {
    let best = Infinity;
    for (let first = 0; first < peopleRow.length; first++) {
        const trips = [];
        for (let i = 0; i < peopleRow.length; i++) {
            const r = peopleRow[i], c = peopleCol[i];
            const back = Math.abs(r - towerRow) + Math.abs(c - towerCol);
            // Only the first trip walks out from the start cell.
            const out = i === first ? Math.abs(r - startRow) + Math.abs(c - startCol) : back;
            trips.push(out + back);
        }
        const walked = trips.reduce((sum, trip) => sum + trip, 0);
        best = Math.min(best, walked);
    }
    return best;
}
