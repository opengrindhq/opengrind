def abbreviate(word):
    if len(word) <= 2:
        return word
    return word[0] + str(len(word) - 2) + word[-1]


class ValidWordAbbr:
    def __init__(self, dictionary):
        self.words_by_abbr = {}
        for w in dictionary:
            key = abbreviate(w)
            self.words_by_abbr.setdefault(key, set()).add(w)

    def is_unique(self, word):
        key = abbreviate(word)
        group = self.words_by_abbr.get(key)
        return group is None or group <= {word}
