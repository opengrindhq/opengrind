function isBetween(ch, first, last) {
    const inside = ch >= first && ch <= last;  // both ends belong to the run
    return inside;
}

function classifyCharacterCase(ch) {
    const isUpper = isBetween(ch, 'A', 'Z');
    const isLower = isBetween(ch, 'a', 'z');
    if (isUpper) return 1;
    if (isLower) return 0;
    return -1;
}
