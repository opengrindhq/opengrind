function minOperations(s) {
    let mismatches = 0;
    for (let i = 0; i < s.length; i++) {
        const expected = i % 2 === 0 ? '0' : '1';
        if (s[i] !== expected) mismatches++;
    }
    return Math.min(mismatches, s.length - mismatches);
}
