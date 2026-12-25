function prefixCount(words, pref) {
    const m = pref.length;
    let count = 0;
    for (let i = 0; i < words.length; i++) {
        const w = words[i];
        // A word shorter than pref gives all its letters, which can never equal pref.
        const lead = w.slice(0, m);
        if (lead === pref) count++;
    }
    return count;
}
