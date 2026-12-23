class StreamChecker:
    def __init__(self, words):
        self.words = set(words)
        self.longest = max(len(w) for w in words)
        self.recent = ""

    def query(self, letter):
        # Keep only the letters that could still be part of a word.
        self.recent = (self.recent + letter)[-self.longest :]
        for length in range(1, len(self.recent) + 1):
            start = len(self.recent) - length
            ending = self.recent[start:]
            if ending in self.words:
                return True
        return False
