function letterMask(word) {
    let mask = 0;
    for (const ch of word) {
        mask |= 1 << (ch.charCodeAt(0) - 97);
    }
    return mask;
}

function wordCount(startWords, targetWords) {
    const starts = new Set();
    for (const word of startWords) {
        const mask = letterMask(word);
        starts.add(mask);
    }
    let count = 0;
    for (const word of targetWords) {
        const mask = letterMask(word);
        for (const ch of word) {
            const bit = 1 << (ch.charCodeAt(0) - 97);
            const rest = mask ^ bit;
            if (starts.has(rest)) {
                count++;
                break;
            }
        }
    }
    return count;
}
