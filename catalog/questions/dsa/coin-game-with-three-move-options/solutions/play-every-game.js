function coinGameWinner(n, a, b) {
    // Does the player to move win from this many coins?
    function wins(pile) {
        for (const move of [1, a, b]) {
            const left = pile - move;
            if (left >= 0) {
                const theirs = wins(left);  // does the other player win from what is left?
                const good = !theirs;
                if (good) return true;
            }
        }
        return false;
    }

    return wins(n) ? 1 : 0;
}
