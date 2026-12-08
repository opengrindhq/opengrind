def abbreviate(word):
    if len(word) <= 2:
        return word
    return word[0] + str(len(word) - 2) + word[-1]


class ValidWordAbbr:
    def __init__(self, dictionary):
        self.seen = {abbreviate(w) for w in dictionary}

    def is_unique(self, word):
        return abbreviate(word) not in self.seen
