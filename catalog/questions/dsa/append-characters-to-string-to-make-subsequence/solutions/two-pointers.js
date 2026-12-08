function appendCharacters(s, t) {
    let matched = 0;  // how many letters of t are already matched, in order
    for (const c of s) {
        if (matched < t.length && c === t[matched]) matched++;
    }
    return t.length - matched;
}
