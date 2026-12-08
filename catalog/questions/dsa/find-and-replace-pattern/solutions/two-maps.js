function findAndReplacePattern(words, pattern) {
    const out = [];
    for (const word of words) {
        const forward = new Map();
        const backward = new Map();
        let ok = true;
        for (let i = 0; i < pattern.length && ok; i++) {
            const p = pattern[i];
            const c = word[i];
            if (!forward.has(p)) forward.set(p, c);
            if (!backward.has(c)) backward.set(c, p);
            if (forward.get(p) !== c || backward.get(c) !== p) ok = false;
        }
        if (ok) out.push(word);
    }
    return out;
}
