function findWordsContaining(words, x) {
    const found = [];
    for (let i = 0; i < words.length; i++) {
        if (words[i].includes(x)) found.push(i);
    }
    return found;
}
