function wholeWordTags(sentence, tags) {
    const words = new Set(sentence.toLowerCase().split(" ").filter(w => w.length > 0));
    return tags.filter(tag => words.has(tag.toLowerCase()));
}
