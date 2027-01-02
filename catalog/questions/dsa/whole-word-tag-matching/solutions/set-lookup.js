function wholeWordTags(sentence, tags) {
    const words = new Set();
    for (const word of sentence.toLowerCase().split(" ")) {
        if (word.length > 0) words.add(word);
    }
    const result = [];
    for (const tag of tags) {
        const lowered = tag.toLowerCase();
        if (words.has(lowered)) result.push(tag);
    }
    return result;
}
