class WordDictionary:
    def __init__(self):
        self.words = []

    def add_word(self, word: str) -> None:
        self.words.append(word)

    def search(self, word: str) -> bool:
        for i, stored in enumerate(self.words):
            j = 0  # how many letters agree so far, where a dot agrees with any letter
            if len(stored) != len(word):
                continue  # a word of another length can never match
            while j < len(word) and (word[j] == "." or word[j] == stored[j]):
                j += 1
            if j == len(word):
                return True
        return False
