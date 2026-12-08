function prefixCount(words, pref) {
    let count = 0;
    for (const w of words) {
        if (w.slice(0, pref.length) === pref) count++;
    }
    return count;
}
