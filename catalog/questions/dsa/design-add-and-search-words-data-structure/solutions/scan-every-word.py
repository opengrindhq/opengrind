class WordDictionary:
    def __init__(self):
        self.words = []

    def add_word(self, word: str) -> None:
        self.words.append(word)

    def search(self, word: str) -> bool:
        for stored in self.words:
            if len(stored) == len(word) and all(q == "." or q == c for q, c in zip(word, stored)):
                return True
        return False
