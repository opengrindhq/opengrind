function winnerOfGame(colors) {
    const pieces = colors.split("");
    let turn = 0; // 0 is Alice, 1 is Bob
    while (true) {
        const mine = turn === 0 ? "A" : "B";
        let found = -1;
        for (let i = 1; i + 1 < pieces.length; i++) {
            if (pieces[i - 1] === mine && pieces[i] === mine && pieces[i + 1] === mine) {
                found = i;
                break;
            }
        }
        // The player to move has no legal removal and loses.
        if (found < 0) return turn === 1;
        pieces.splice(found, 1);
        turn ^= 1;
    }
}
