function maxCoinValue(coin) {
    const memo = new Map();

    function best(v) {
        if (v === 0) return 0;
        if (memo.has(v)) return memo.get(v);
        const result = Math.max(v, best(Math.floor(v / 2)) + best(Math.floor(v / 3)) + best(Math.floor(v / 4)));
        memo.set(v, result);
        return result;
    }

    return best(coin);
}
