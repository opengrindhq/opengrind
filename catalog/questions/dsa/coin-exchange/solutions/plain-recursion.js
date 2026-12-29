function maxCoinValue(coin) {
    function best(v) {
        if (v < 2) return v;  // a coin of 0 or 1 only exchanges for coins worth 0
        let exchanged = 0;
        for (const part of [2, 3, 4]) {
            exchanged += best(Math.floor(v / part));
        }
        const result = Math.max(v, exchanged);
        return result;
    }

    return best(coin);
}
