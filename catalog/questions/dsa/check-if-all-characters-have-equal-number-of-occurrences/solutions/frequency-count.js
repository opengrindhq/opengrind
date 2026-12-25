function areOccurrencesEqual(s) {
    const counts = new Map();
    for (const letter of s) {
        const count = (counts.get(letter) || 0) + 1;
        counts.set(letter, count);
    }
    const target = counts.values().next().value; // the count of the first letter; any letter's would do
    for (const otherCount of counts.values()) {
        if (otherCount !== target) {
            return false; // two letters with different counts settle it
        }
    }
    return true;
}
