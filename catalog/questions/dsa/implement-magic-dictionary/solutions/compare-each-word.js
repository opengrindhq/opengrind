class MagicDictionary {
  constructor() {
    this.words = [];
  }

  buildDict(dictionary) {
    this.words = dictionary.slice();
  }

  search(searchWord) {
    for (const word of this.words) {
      if (word.length !== searchWord.length) {
        continue;
      }
      let differences = 0;
      for (let i = 0; i < word.length && differences <= 1; i++) {
        if (word[i] !== searchWord[i]) {
          differences++;
        }
      }
      if (differences === 1) {
        return true;
      }
    }
    return false;
  }
}
