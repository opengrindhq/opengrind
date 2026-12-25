function sortSentence(s) {
    const words = s.split(" ");
    const slots = new Array(words.length).fill("");
    for (let i = 0; i < words.length; i++) {
        const word = words[i];
        const digit = Number(word[word.length - 1]);
        const position = digit - 1; // digits count from 1, slots from 0
        const letters = word.slice(0, -1);
        slots[position] = letters;
    }
    return slots.join(" ");
}
