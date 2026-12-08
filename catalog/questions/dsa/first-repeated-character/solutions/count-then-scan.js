function firstRepeated(s) {
    const counts = new Array(26).fill(0);
    for (const ch of s) {
        counts[ch.charCodeAt(0) - 97]++;
    }
    for (const ch of s) {
        if (counts[ch.charCodeAt(0) - 97] >= 2) {
            return ch;
        }
    }
    return '%';
}
