function isIsogram(text) {
    const seen = new Set();
    for (const ch of text.toLowerCase()) {
        if (ch < 'a' || ch > 'z') continue;
        if (seen.has(ch)) return false;
        seen.add(ch);
    }
    return true;
}
