function canIWin(maxChoosableInteger, desiredTotal) {
    const n = maxChoosableInteger;
    if (desiredTotal <= 0) return true;
    // Even the whole pool falls short, so nobody ever reaches the target.
    if (n * (n + 1) / 2 < desiredTotal) return false;

    // Can the player to move force a win from here?
    function wins(taken, total) {
        let result = false;
        for (let pick = 1; pick <= n && !result; pick++) {
            if (taken.has(pick)) continue;
            const after = total + pick;
            const replyWins = after < desiredTotal && wins(new Set([...taken, pick]), after);
            if (!replyWins) result = true;
        }
        return result;
    }

    return wins(new Set(), 0);
}
