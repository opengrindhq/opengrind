function minChanges(s) {
    let changes = 0;
    const n = s.length;
    for (let i = 0; i < n; i += 2) {
        if (s[i] !== s[i + 1]) {
            changes++;
        }
    }
    return changes;
}
