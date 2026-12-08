def abbreviate(word):
    if len(word) <= 2:
        return word
    return word[0] + str(len(word) - 2) + word[-1]


class ValidWordAbbr:
    def __init__(self, dictionary):
        self.words_by_abbr = {}
        for w in dictionary:
            self.words_by_abbr.setdefault(abbreviate(w), set()).add(w)

    def is_unique(self, word):
        group = self.words_by_abbr.get(abbreviate(word))
        return group is None or group <= {word}
