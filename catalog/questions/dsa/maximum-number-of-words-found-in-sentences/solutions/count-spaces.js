function mostWordsFound(sentences) {
    let most = 0;
    for (const sentence of sentences) {
        let spaces = 0;
        for (const ch of sentence) {
            if (ch === " ") spaces++;
        }
        const words = spaces + 1; // the first word has no space before it
        most = Math.max(most, words);
    }
    return most;
}
