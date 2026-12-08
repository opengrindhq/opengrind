class MagicDictionary:
    def __init__(self):
        self.words = []

    def build_dict(self, dictionary):
        self.words = list(dictionary)

    def search(self, search_word):
        # Wrong on purpose: a stored word with zero differences is accepted as well as one with exactly one.
        for word in self.words:
            if len(word) != len(search_word):
                continue
            differences = 0
            for a, b in zip(word, search_word):
                if a != b:
                    differences += 1
                    if differences > 1:
                        break
            if differences <= 1:
                return True
        return False
