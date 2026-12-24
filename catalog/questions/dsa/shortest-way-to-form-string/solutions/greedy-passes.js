function shortestWay(source, target) {
    const inSource = new Set(source);
    for (const c of target) {
        if (!inSource.has(c)) return -1;
    }
    let passes = 0;
    let start = 0;  // where the next piece begins in target
    while (start < target.length) {
        passes++;
        let end = start;
        for (const ch of source) {
            if (end < target.length && ch === target[end]) end++;
        }
        start = end;
    }
    return passes;
}
