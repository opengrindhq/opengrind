function maxCoinValue(coin) {
    const memo = new Map([[0, 0]]);

    function best(v) {
        if (!memo.has(v)) {
            const half = Math.floor(v / 2);
            const third = Math.floor(v / 3);
            const quarter = Math.floor(v / 4);
            const fromHalf = best(half);
            const fromThird = best(third);
            const fromQuarter = best(quarter);
            const exchanged = fromHalf + fromThird + fromQuarter;
            memo.set(v, Math.max(v, exchanged));
        }
        return memo.get(v);
    }

    return best(coin);
}
