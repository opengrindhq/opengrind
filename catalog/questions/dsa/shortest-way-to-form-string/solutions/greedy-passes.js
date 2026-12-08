function shortestWay(source, target) {
    const inSource = new Set(source);
    for (const c of target) {
        if (!inSource.has(c)) return -1;
    }
    let passes = 0, j = 0;
    while (j < target.length) {
        passes++;
        for (let i = 0; i < source.length && j < target.length; i++) {
            if (source[i] === target[j]) j++;
        }
    }
    return passes;
}
