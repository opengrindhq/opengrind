function integerReplacement(n) {
    const memo = new Map([[1, 0]]);

    function fewest(m) {
        if (memo.has(m)) {
            return memo.get(m);
        }
        let rest;
        if (m % 2 === 0) {
            rest = fewest(m / 2);
        } else {
            const down = fewest(m - 1);
            const up = fewest(m + 1);
            rest = Math.min(down, up);
        }
        const best = rest + 1;
        memo.set(m, best);
        return best;
    }

    return fewest(n);
}
