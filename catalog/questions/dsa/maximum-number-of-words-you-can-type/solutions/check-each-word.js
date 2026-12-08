function canBeTypedWords(text, brokenLetters) {
    const broken = new Set(brokenLetters);
    let typed = 0;
    for (const word of text.split(" ")) {
        if (![...word].some((letter) => broken.has(letter))) {
            typed++;
        }
    }
    return typed;
}
