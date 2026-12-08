function letterMask(word) {
    let mask = 0;
    for (const ch of word) {
        mask |= 1 << (ch.charCodeAt(0) - 97);
    }
    return mask;
}

function wordCount(startWords, targetWords) {
    const starts = new Set(startWords.map(letterMask));
    let count = 0;
    for (const word of targetWords) {
        const mask = letterMask(word);
        for (const ch of word) {
            if (starts.has(mask ^ (1 << (ch.charCodeAt(0) - 97)))) {
                count++;
                break;
            }
        }
    }
    return count;
}
