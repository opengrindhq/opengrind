function hasOneCharDifference(strings) {
    const unique = new Set(strings);
    const seen = new Set();
    for (const s of unique) {
        for (let i = 0; i < s.length; i++) {
            const key = i + ':' + s.slice(0, i) + '*' + s.slice(i + 1);
            if (seen.has(key)) return true;
            seen.add(key);
        }
    }
    return false;
}
