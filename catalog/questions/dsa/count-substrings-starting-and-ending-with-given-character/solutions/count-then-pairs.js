function countSubstrings(s, c) {
    let k = 0;
    for (const ch of s) {
        if (ch === c) k++;
    }
    return k * (k + 1) / 2;
}
