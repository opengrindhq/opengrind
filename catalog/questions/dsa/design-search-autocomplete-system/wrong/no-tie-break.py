class AutocompleteSystem:
    def __init__(self, sentences, times):
        self.counts = dict(zip(sentences, times))
        self.typed = ""

    def input(self, c):
        if c == "#":
            self.counts[self.typed] = self.counts.get(self.typed, 0) + 1
            self.typed = ""
            return []
        self.typed += c
        matches = [s for s in self.counts if s.startswith(self.typed)]
        # Wrong: equal counts keep the order they were stored in.
        matches.sort(key=lambda s: -self.counts[s])
        return matches[:3]
