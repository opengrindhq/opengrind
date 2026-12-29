function canBeTypedWords(text, brokenLetters) {
    let typed = 0;
    const words = text.split(" ");
    for (const word of words) {
        let canType = true;
        for (const letter of word) {
            for (const key of brokenLetters) {
                if (key === letter) {
                    canType = false;
                    break;
                }
            }
            if (!canType) break;
        }
        if (canType) typed++;
    }
    return typed;
}
