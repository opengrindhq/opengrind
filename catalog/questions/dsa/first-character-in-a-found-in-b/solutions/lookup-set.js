function firstSharedIndex(a, b) {
    const seen = new Set(b);
    for (let i = 0; i < a.length; i++) {
        if (seen.has(a[i])) return i;
    }
    return -1;
}
