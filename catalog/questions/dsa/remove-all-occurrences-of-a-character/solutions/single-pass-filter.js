function removeAllOccurrences(s, x) {
    let out = '';
    for (const c of s) {
        if (c !== x) out += c;
    }
    return out;
}
