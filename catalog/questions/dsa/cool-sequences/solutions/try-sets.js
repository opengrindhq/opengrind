function gcd(a, b) {
    while (b !== 0) [a, b] = [b, a % b];
    return a;
}

function coolSequence(n) {
    if (n <= 2) return [-1];
    // 1 shares nothing with any sum, so start from 2.
    const picks = [];
    for (let a = 2; a <= n + 1; a++) picks.push(a);
    while (true) {
        let total = 0;
        let common = 0;
        for (const a of picks) {
            total += a;
            common = gcd(common, a);
        }
        const shares = picks.map((a) => gcd(a, total));
        if (common === 1 && !shares.includes(1)) return picks;
        // Move on to the next set: raise the last number that can still grow.
        let i = n - 1;
        while (i >= 0 && picks[i] === 60000 - (n - 1 - i)) i--;
        if (i < 0) return [-1];
        picks[i]++;
        for (let j = i + 1; j < n; j++) picks[j] = picks[j - 1] + 1;
    }
}
