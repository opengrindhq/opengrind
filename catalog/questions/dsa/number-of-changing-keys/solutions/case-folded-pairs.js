function countKeyChanges(s) {
    let changes = 0;
    for (let i = 1; i < s.length; i++) {
        const before = s[i - 1].toLowerCase();
        const key = s[i].toLowerCase();
        if (key !== before) changes++;
    }
    return changes;
}
