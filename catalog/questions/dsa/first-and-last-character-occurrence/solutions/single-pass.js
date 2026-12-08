function firstLast(s, c) {
    let first = -1, last = -1;
    for (let i = 0; i < s.length; i++) {
        if (s[i] === c) {
            if (first < 0) first = i;
            last = i;
        }
    }
    if (first < 0) return [];
    return [first, last];
}
