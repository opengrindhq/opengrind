function sparseSearch(words, target) {
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        if (word === target) return i;
    }
    return -1;
}
