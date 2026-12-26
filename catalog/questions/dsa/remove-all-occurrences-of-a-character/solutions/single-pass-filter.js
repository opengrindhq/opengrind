function removeAllOccurrences(s, x) {
    let kept = '';
    for (const ch of s) {
        if (ch !== x) kept += ch;
    }
    return kept;
}
