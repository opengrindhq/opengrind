class AutocompleteSystem:
    def __init__(self, sentences, times):
        self.counts = dict(zip(sentences, times))
        self.typed = ""

    def input(self, c):
        if c == "#":
            # Wrong: a finished text that is already stored starts over at one.
            self.counts[self.typed] = 1
            self.typed = ""
            return []
        self.typed += c
        matches = [s for s in self.counts if s.startswith(self.typed)]
        matches.sort(key=lambda s: (-self.counts[s], s))
        return matches[:3]
