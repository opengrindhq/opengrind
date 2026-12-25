function mostWordsFound(sentences) {
    let most = 0;
    for (const sentence of sentences) {
        const pieces = sentence.split(" "); // a new list, one item for each word
        const words = pieces.length;
        most = Math.max(most, words);
    }
    return most;
}
