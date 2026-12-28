function winnerOfCandies(x, y) {
    const holds = [x, y];
    let player = 0;
    let move = 1;
    while (holds[player] >= move) {
        const left = holds[player] - move;
        holds[player] = left;
        holds[1 - player] += move;
        player = 1 - player;
        move += 1;
    }
    // The player who could not give the required amount loses.
    return player === 1;
}
