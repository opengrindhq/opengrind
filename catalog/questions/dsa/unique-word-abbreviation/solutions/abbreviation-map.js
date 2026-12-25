function abbreviate(word) {
    if (word.length <= 2) return word;
    return word[0] + (word.length - 2) + word[word.length - 1];
}

class ValidWordAbbr {
    constructor(dictionary) {
        this.wordsByAbbr = new Map();
        for (const w of dictionary) {
            const key = abbreviate(w);
            if (!this.wordsByAbbr.has(key)) this.wordsByAbbr.set(key, new Set());
            this.wordsByAbbr.get(key).add(w);
        }
    }

    isUnique(word) {
        const key = abbreviate(word);
        const group = this.wordsByAbbr.get(key);
        return group === undefined || (group.size === 1 && group.has(word));
    }
}
