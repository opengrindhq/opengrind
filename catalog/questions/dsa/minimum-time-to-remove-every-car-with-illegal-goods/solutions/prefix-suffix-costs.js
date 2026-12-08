function minimumTime(s) {
    const n = s.length;
    const fromLeft = new Array(n + 1).fill(0);
    for (let i = 1; i <= n; i++) {
        const car = s[i - 1] === '1' ? 2 : 0;
        fromLeft[i] = Math.min(i, fromLeft[i - 1] + car);
    }
    const fromRight = new Array(n + 1).fill(0);
    for (let j = 1; j <= n; j++) {
        const car = s[n - j] === '1' ? 2 : 0;
        fromRight[j] = Math.min(j, fromRight[j - 1] + car);
    }
    let best = fromRight[n];
    for (let i = 0; i <= n; i++) {
        best = Math.min(best, fromLeft[i] + fromRight[n - i]);
    }
    return best;
}
