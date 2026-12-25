function minimumDeletions(s) {
    const n = s.length;
    // bBefore[k] counts the b's in the first k letters.
    const bBefore = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        bBefore[i + 1] = bBefore[i] + (s[i] === "b" ? 1 : 0);
    }
    // aAfter[k] counts the a's from position k to the end.
    const aAfter = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        aAfter[i] = aAfter[i + 1] + (s[i] === "a" ? 1 : 0);
    }
    let best = n;
    for (let split = 0; split <= n; split++) {
        const bLeft = bBefore[split];
        const aRight = aAfter[split];
        const cost = bLeft + aRight;
        best = Math.min(best, cost);
    }
    return best;
}
