function canIWin(maxChoosableInteger, desiredTotal) {
    if (desiredTotal <= 0) return true;
    const n = maxChoosableInteger;
    if (n * (n + 1) / 2 < desiredTotal) return false;
    const seen = new Map();

    function wins(used, total) {
        if (seen.has(used)) return seen.get(used);
        let result = false;
        for (let pick = 1; pick <= n && !result; pick++) {
            const bit = 1 << pick;
            if (used & bit) continue;
            if (total + pick >= desiredTotal || !wins(used | bit, total + pick)) result = true;
        }
        seen.set(used, result);
        return result;
    }

    return wins(0, 0);
}
