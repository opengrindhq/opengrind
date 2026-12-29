function maxDancePairs(males, females) {
    // Both lists are sorted. p is the shortest one still waiting in small.
    const countPairs = (small, big) => {
        let p = 0;
        for (const tall of big) {
            if (p < small.length) {
                const shortest = small[p];
                if (shortest < tall) p++;
            }
        }
        return p;
    };

    const maleTaller = [], maleShorter = [], femaleTaller = [], femaleShorter = [];
    for (const m of males) {
        if (m > 0) maleTaller.push(m); else maleShorter.push(-m);
    }
    for (const f of females) {
        if (f > 0) femaleTaller.push(f); else femaleShorter.push(-f);
    }

    for (const group of [maleTaller, maleShorter, femaleTaller, femaleShorter]) {
        group.sort((a, b) => a - b);
    }
    return countPairs(maleTaller, femaleShorter) + countPairs(femaleTaller, maleShorter);
}
