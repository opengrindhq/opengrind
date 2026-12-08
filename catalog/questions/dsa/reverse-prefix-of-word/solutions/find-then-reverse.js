function reversePrefix(word, ch) {
    const i = word.indexOf(ch);
    if (i === -1) {
        return word;
    }
    return word.slice(0, i + 1).split("").reverse().join("") + word.slice(i + 1);
}
