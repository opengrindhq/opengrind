function countFairIndexes(a, b) {
    let totalA = 0, totalB = 0;
    for (const x of a) totalA += x;
    for (const x of b) totalB += x;
    if (totalA !== totalB || totalA % 2 !== 0) return 0;
    const half = totalA / 2;
    let leftA = 0, leftB = 0, count = 0;
    for (let k = 0; k + 1 < a.length; k++) {
        leftA += a[k];
        leftB += b[k];
        if (leftA === half && leftB === half) count++;
    }
    return count;
}
