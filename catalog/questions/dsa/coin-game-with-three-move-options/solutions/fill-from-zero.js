function coinGameWinner(n, a, b) {
    // wins[pile] says whether the player to move wins. With 0 coins there is no move, so that is a loss.
    const wins = new Array(n + 1).fill(false);
    for (let pile = 1; pile <= n; pile++) {
        let win = false;
        for (const move of [1, a, b]) {
            const left = pile - move;
            if (left >= 0 && !wins[left]) {
                win = true;
                break;
            }
        }
        wins[pile] = win;
    }
    return wins[n] ? 1 : 0;
}
