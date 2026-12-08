function areOccurrencesEqual(s) {
    const counts = new Map();
    for (const ch of s) {
        counts.set(ch, (counts.get(ch) || 0) + 1);
    }
    const target = counts.values().next().value;
    for (const count of counts.values()) {
        if (count !== target) {
            return false;
        }
    }
    return true;
}
