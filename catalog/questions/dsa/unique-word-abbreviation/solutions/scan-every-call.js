function abbreviate(word) {
    if (word.length <= 2) return word;
    return word[0] + (word.length - 2) + word[word.length - 1];
}

class ValidWordAbbr {
    constructor(dictionary) {
        this.words = [...dictionary];
    }

    isUnique(word) {
        const target = abbreviate(word);
        for (const w of this.words) {
            const key = abbreviate(w);
            if (key === target && w !== word) return false;
        }
        return true;
    }
}
