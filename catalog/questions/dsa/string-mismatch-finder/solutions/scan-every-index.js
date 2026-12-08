function mismatches(s1, s2) {
    const diffs = [];
    for (let i = 0; i < s1.length; i++) {
        if (s1[i] !== s2[i]) diffs.push(i);
    }
    if (diffs.length === 0) return [-1];
    return diffs;
}
