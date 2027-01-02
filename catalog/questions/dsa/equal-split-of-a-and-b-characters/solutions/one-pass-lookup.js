function equalSplitCuts(text) {
    const n = text.length;
    let totalA = 0;
    for (const c of text) {
        if (c === 'a') totalA++;
    }
    const halfA = totalA / 2;
    const halfB = (n - totalA) / 2;
    const firstAt = new Map();  // both counts packed into one key -> the cut
    let bestI = -1, bestJ = -1;
    let pa = 0, pb = 0;
    for (let j = 0; j <= n; j++) {
        if (j > 0) {
            if (text[j - 1] === 'a') pa++;
            else pb++;
        }
        // Alice's piece ends at j, so these letters must come before her first cut.
        const needA = pa - halfA, needB = pb - halfB;
        if (needA >= 0 && needB >= 0 && firstAt.has(needA * (n + 1) + needB)) {
            const i = firstAt.get(needA * (n + 1) + needB);
            if (bestI < 0 || i < bestI || (i === bestI && j < bestJ)) {
                bestI = i;
                bestJ = j;
            }
        }
        const key = pa * (n + 1) + pb;
        if (!firstAt.has(key)) firstAt.set(key, j);
    }
    return [bestI, bestJ];
}
