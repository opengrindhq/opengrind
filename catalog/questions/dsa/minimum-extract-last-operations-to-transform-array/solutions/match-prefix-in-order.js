function minExtractOperations(current, desired) {
    if (current.length !== desired.length) return -1;
    const a = [...current].sort((x, y) => x - y);
    const b = [...desired].sort((x, y) => x - y);
    if (a.some((v, i) => v !== b[i])) return -1;
    let kept = 0;
    for (const value of desired) {
        if (kept < current.length && value === current[kept]) kept++;
    }
    return current.length - kept;
}
