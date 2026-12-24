class MagicDictionary {
  constructor() {
    this.words = new Set();
  }

  buildDict(dictionary) {
    this.words = new Set(dictionary);
  }

  search(searchWord) {
    const alphabet = "abcdefghijklmnopqrstuvwxyz";
    for (let i = 0; i < searchWord.length; i++) {
      const own = searchWord.charCodeAt(i) - "a".charCodeAt(0);
      for (let change = 0; change < 26; change++) {
        if (change === own) {
          continue;
        }
        const candidate = searchWord.slice(0, i) + alphabet[change] + searchWord.slice(i + 1);
        if (this.words.has(candidate)) {
          return true;
        }
      }
    }
    return false;
  }
}
