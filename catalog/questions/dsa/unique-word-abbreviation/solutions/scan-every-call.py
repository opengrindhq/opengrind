def abbreviate(word):
    if len(word) <= 2:
        return word
    return word[0] + str(len(word) - 2) + word[-1]


class ValidWordAbbr:
    def __init__(self, dictionary):
        self.words = list(dictionary)

    def is_unique(self, word):
        target = abbreviate(word)
        return all(w == word or abbreviate(w) != target for w in self.words)
