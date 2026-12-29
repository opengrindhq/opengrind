function longestRepeatApart(s) {
    const n = s.length;
    let bestLen = 0, bestStart = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const gap = j - i;
            let k = 0;
            // Stop at the gap: one more letter and the first copy would run into the second.
            while (k < gap && j + k < n && s[i + k] === s[j + k]) k++;
            if (k > bestLen) {
                bestLen = k;
                bestStart = i;
            }
        }
    }
    return bestLen > 0 ? s.substring(bestStart, bestStart + bestLen) : "-1";
}
