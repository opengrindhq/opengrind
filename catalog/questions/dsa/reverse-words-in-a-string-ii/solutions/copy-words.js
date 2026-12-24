function reverseWords(s) {
    // Not in place: the words are copied out, reversed, and copied back.
    const words = s.join("").split(" ");
    words.reverse();
    let end = 0;
    for (const word of words) {
        if (end > 0) s[end++] = " ";
        for (const letter of word) s[end++] = letter;
    }
}
