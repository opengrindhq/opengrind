function countChar(s, c) {
    let count = 0;
    for (const ch of s) {
        if (ch === c) count++;
    }
    return count;
}
