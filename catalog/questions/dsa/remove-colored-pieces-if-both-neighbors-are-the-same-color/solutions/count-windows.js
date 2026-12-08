function winnerOfGame(colors) {
    let aliceMoves = 0, bobMoves = 0;
    for (let i = 1; i + 1 < colors.length; i++) {
        const triple = colors.slice(i - 1, i + 2);
        if (triple === "AAA") aliceMoves++;
        else if (triple === "BBB") bobMoves++;
    }
    return aliceMoves > bobMoves;
}
