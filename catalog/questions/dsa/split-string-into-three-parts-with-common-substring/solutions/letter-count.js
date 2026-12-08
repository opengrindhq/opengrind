function canSplit(s) {
    const counts = new Array(26).fill(0);
    for (const ch of s) {
        if (++counts[ch.charCodeAt(0) - 97] >= 3) return true;
    }
    return false;
}
