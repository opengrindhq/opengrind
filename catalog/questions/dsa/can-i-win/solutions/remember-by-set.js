function canIWin(maxChoosableInteger, desiredTotal) {
    if (desiredTotal <= 0) return true;
    const n = maxChoosableInteger;
    // Even the whole pool falls short, so nobody ever reaches the target.
    if (n * (n + 1) / 2 < desiredTotal) return false;
    const seen = new Map();

    function wins(used, total) {
        // The total is fixed by the picks, so the set of picks alone is the key.
        if (seen.has(used)) return seen.get(used);
        let result = false;
        for (let pick = 1; pick <= n && !result; pick++) {
            const bit = 1 << pick;
            if (used & bit) continue;
            const after = total + pick;
            const replyWins = after < desiredTotal && wins(used | bit, after);
            if (!replyWins) result = true;
        }
        seen.set(used, result);
        return result;
    }

    return wins(0, 0);
}
