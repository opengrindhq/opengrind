function stoneGame(piles) {
    let total = 0, evenPositions = 0;
    piles.forEach((pile, i) => {
        total += pile;
        if (i % 2 === 0) {
            evenPositions += pile;
        }
    });
    return 2 * Math.max(evenPositions, total - evenPositions) > total;
}
