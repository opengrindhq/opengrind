function mostCommonFrequency(nums) {
    const counts = new Map();
    for (const x of nums) counts.set(x, (counts.get(x) || 0) + 1);
    const byCount = new Map();
    for (const c of counts.values()) byCount.set(c, (byCount.get(c) || 0) + 1);
    const keys = [...byCount.keys()].sort((a, b) => a - b);
    let bestF = 0, bestC = 0;
    for (const f of keys) {
        if (byCount.get(f) > bestC) {
            bestF = f;
            bestC = byCount.get(f);
        }
    }
    return bestF;
}
