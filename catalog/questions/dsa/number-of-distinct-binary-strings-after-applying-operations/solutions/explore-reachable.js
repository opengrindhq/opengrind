function countReachable(s, k) {
    const MOD = 1000000007;
    const n = s.length;
    const windows = n - k + 1;
    // Each string is kept as an integer: string position j is bit n - 1 - j.
    const start = BigInt('0b' + s);
    const masks = [];
    for (let i = 0; i < windows; i++) masks.push(((1n << BigInt(k)) - 1n) << BigInt(n - k - i));
    const seen = new Set([start]);
    const frontier = [start];
    while (frontier.length > 0) {
        const state = frontier.pop();
        for (const mask of masks) {
            const nxt = state ^ mask;
            if (!seen.has(nxt)) {
                seen.add(nxt);
                frontier.push(nxt);
            }
        }
    }
    return seen.size % MOD;
}
