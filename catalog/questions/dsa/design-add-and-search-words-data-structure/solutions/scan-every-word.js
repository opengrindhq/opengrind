class WordDictionary {
    constructor() {
        this.words = [];
    }

    addWord(word) {
        this.words.push(word);
    }

    search(word) {
        for (let i = 0; i < this.words.length; i++) {
            const stored = this.words[i];
            let j = 0; // how many letters agree so far, where a dot agrees with any letter
            if (stored.length !== word.length) continue; // a word of another length can never match
            while (j < word.length && (word[j] === "." || word[j] === stored[j])) j++;
            if (j === word.length) return true;
        }
        return false;
    }
}
