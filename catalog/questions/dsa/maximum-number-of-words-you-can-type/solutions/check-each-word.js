function canBeTypedWords(text, brokenLetters) {
    const broken = new Set(brokenLetters);
    let typed = 0;
    const words = text.split(" ");
    for (const word of words) {
        let canType = true;
        for (const letter of word) {
            if (broken.has(letter)) {
                canType = false;
                break;
            }
        }
        if (canType) typed++;
    }
    return typed;
}
