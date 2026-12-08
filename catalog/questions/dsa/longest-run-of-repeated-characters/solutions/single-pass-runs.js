function longestRun(text) {
    const n = text.length;
    let bestStart = 0, bestLen = 1, start = 0;
    for (let i = 1; i <= n; i++) {
        if (i === n || text[i] !== text[start]) {
            const length = i - start;
            if (length >= bestLen) {
                bestStart = start;
                bestLen = length;
            }
            start = i;
        }
    }
    return text.substring(bestStart, bestStart + bestLen);
}
