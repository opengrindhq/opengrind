function findOccurrences(text, first, second) {
    const words = text.split(" ");
    const result = [];
    for (let i = 0; i + 2 < words.length; i++) {
        if (words[i] === first && words[i + 1] === second) {
            result.push(words[i + 2]);
        }
    }
    return result;
}
