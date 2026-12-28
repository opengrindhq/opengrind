function hasOneCharDifference(strings) {
    const unique = new Set(strings);
    const seen = new Set();
    for (const word of unique) {
        for (let i = 0; i < word.length; i++) {
            const hidden = word.slice(0, i) + '*' + word.slice(i + 1);
            if (seen.has(hidden)) return true;
            seen.add(hidden);
        }
    }
    return false;
}
