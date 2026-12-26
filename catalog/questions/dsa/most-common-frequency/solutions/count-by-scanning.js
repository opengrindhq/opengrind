function mostCommonFrequency(nums) {
    // Scan the whole list once for each distinct value.
    const freqs = [];
    for (const v of new Set(nums)) {
        let f = 0;
        for (const x of nums) {
            if (x === v) f++;
        }
        freqs.push(f);
    }
    let bestF = 0, bestCount = 0;
    // Smallest count first.
    const ordered = [...new Set(freqs)].sort((a, b) => a - b);
    for (const f of ordered) {
        const c = freqs.filter((g) => g === f).length;
        if (c > bestCount) {
            bestF = f;
            bestCount = c;
        }
    }
    return bestF;
}
