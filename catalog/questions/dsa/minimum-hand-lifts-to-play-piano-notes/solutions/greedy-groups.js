function minLifts(notes, k) {
    let groups = 1;
    let low = notes[0], high = notes[0];
    for (let i = 1; i < notes.length; i++) {
        low = Math.min(low, notes[i]);
        high = Math.max(high, notes[i]);
        if (high - low > k) {
            groups++;
            low = high = notes[i];
        }
    }
    return groups - 1;
}
