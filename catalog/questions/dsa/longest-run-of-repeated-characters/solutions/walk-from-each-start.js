function longestRun(text) {
    const n = text.length;
    let bestStart = 0, bestLen = 1;
    for (let start = 0; start < n; start++) {
        let end = start + 1;
        while (end < n && text[end] === text[start]) {
            end++;
        }
        const length = end - start;
        if (length >= bestLen) {
            bestStart = start;
            bestLen = length;
        }
    }
    return text.substring(bestStart, bestStart + bestLen);
}
