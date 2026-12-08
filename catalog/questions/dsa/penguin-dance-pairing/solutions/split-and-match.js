function maxDancePairs(males, females) {
    const pick = (values, taller) => values.filter(v => (v > 0) === taller).map(v => Math.abs(v));
    const matchCount = (small, big) => {
        small.sort((a, b) => a - b);
        big.sort((a, b) => a - b);
        let p = 0;
        for (const x of big) {
            if (p < small.length && small[p] < x) p++;
        }
        return p;
    };
    return matchCount(pick(males, true), pick(females, false)) + matchCount(pick(females, true), pick(males, false));
}
