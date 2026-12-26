function winnerOfGame(colors) {
    let aliceMoves = 0, bobMoves = 0;
    for (let mid = 1; mid + 1 < colors.length; mid++) {
        const left = mid - 1, right = mid + 1;
        const triple = colors.slice(left, right + 1);
        if (triple === "AAA") aliceMoves++;
        else if (triple === "BBB") bobMoves++;
    }
    // Each removal takes one move from its owner and gives none to the other, so the winner is decided here.
    return aliceMoves > bobMoves;
}
