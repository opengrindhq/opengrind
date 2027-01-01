function countKeyChanges(s) {
    const keys = [];
    for (const letter of s) {
        keys.push(letter.toLowerCase());  // x and X both become x, the key they share
    }
    let changes = 0;
    for (let i = 1; i < keys.length; i++) {
        const before = keys[i - 1];
        const key = keys[i];
        if (key !== before) changes++;
    }
    return changes;
}
