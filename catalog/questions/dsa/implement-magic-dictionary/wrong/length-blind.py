class MagicDictionary:
    def __init__(self):
        self.words = []

    def build_dict(self, dictionary):
        self.words = list(dictionary)

    def search(self, search_word):
        # Wrong on purpose: the lengths are never compared, so zip stops at the shorter word.
        for word in self.words:
            differences = sum(1 for a, b in zip(word, search_word) if a != b)
            if differences == 1:
                return True
        return False
