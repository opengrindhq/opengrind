function isIsogram(text) {
    const seen = new Set();
    for (const letter of text) {
        const low = letter.toLowerCase();
        if (low < 'a' || low > 'z') continue;
        if (seen.has(low)) return false;
        seen.add(low);
    }
    return true;
}
