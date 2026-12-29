function minimumTime(s) {
    const n = s.length;
    // fromLeft[i]: least time for the first i cars. Car i leaves by the left end, and then so does
    // every car before it, or it doesn't, and then it costs 2 with illegal goods and 0 without.
    const fromLeft = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const payLeft = s[i - 1] === '1' ? 2 : 0;
        const takeLeft = i;
        const addLeft = fromLeft[i - 1] + payLeft;
        fromLeft[i] = Math.min(takeLeft, addLeft);
    }
    // fromRight[j]: the same for the last j cars, which can leave by the right end.
    const fromRight = new Array(n + 1).fill(0);
    for (let j = 1; j <= n; j++) {
        const payRight = s[n - j] === '1' ? 2 : 0;
        const takeRight = j;
        const addRight = fromRight[j - 1] + payRight;
        fromRight[j] = Math.min(takeRight, addRight);
    }
    // Cut the train after `cut` cars and add the two parts.
    let best = fromRight[n];
    for (let cut = 0; cut <= n; cut++) {
        const left = fromLeft[cut];
        const right = fromRight[n - cut];
        const total = left + right;
        best = Math.min(best, total);
    }
    return best;
}
