def abbreviate(word):
    if len(word) <= 2:
        return word
    return word[0] + str(len(word) - 2) + word[-1]


class ValidWordAbbr:
    def __init__(self, dictionary):
        self.groups = {}
        for w in dictionary:
            self.groups.setdefault(abbreviate(w), set()).add(w)

    def is_unique(self, word):
        group = self.groups.get(abbreviate(word))
        return group is None or word in group
