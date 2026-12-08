class WordDictionary:
    def __init__(self):
        self.words = set()

    def add_word(self, word: str) -> None:
        self.words.add(word)

    def search(self, word: str) -> bool:
        # Wrong on purpose: a dot only matches a dot.
        return word in self.words
