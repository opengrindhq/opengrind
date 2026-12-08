class StreamChecker:
    def __init__(self, words):
        # Wrong on purpose: keeps one letter fewer than the longest word needs.
        self.words = set(words)
        self.keep = max(len(w) for w in words) - 1
        self.recent = ""

    def query(self, letter):
        if self.keep > 0:
            self.recent = (self.recent + letter)[-self.keep :]
        else:
            self.recent = ""
        return any(self.recent.endswith(w) for w in self.words)
