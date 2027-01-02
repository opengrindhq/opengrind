function checkKnocks(pattern, knocks, tolerance) {
    if (knocks.length !== pattern.length + 1) return 'deny';
    for (let i = 0; i < pattern.length; i++) {
        const gap = knocks[i + 1] - knocks[i];
        const off = Math.abs(gap - pattern[i]);
        if (off > tolerance) return 'deny';
    }
    return 'unlock';
}
