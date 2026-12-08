function sortSentence(s) {
    const words = s.split(" ");
    const slots = new Array(words.length);
    for (const word of words) {
        slots[Number(word[word.length - 1]) - 1] = word.slice(0, -1);
    }
    return slots.join(" ");
}
