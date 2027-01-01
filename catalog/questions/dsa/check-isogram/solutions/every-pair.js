function isIsogram(text) {
    const lower = text.toLowerCase();
    const n = lower.length;
    for (let i = 0; i < n; i++) {
        if (lower[i] < 'a' || lower[i] > 'z') continue;
        for (let j = i + 1; j < n; j++) {
            if (lower[i] === lower[j]) return false;
        }
    }
    return true;
}
