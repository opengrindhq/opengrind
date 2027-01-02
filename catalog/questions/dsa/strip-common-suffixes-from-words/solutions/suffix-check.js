function stripSuffixes(text) {
    const endings = ['ing', 'ed', 'ly'];
    const words = text.split(' ');
    const out = [];
    for (const word of words) {
        let kept = word;
        for (const ending of endings) {
            const before = word.length - ending.length; // letters in front of the ending
            if (before > 0 && word.endsWith(ending)) {
                kept = word.slice(0, before);
                break;
            }
        }
        out.push(kept);
    }
    return out.join(' ');
}
