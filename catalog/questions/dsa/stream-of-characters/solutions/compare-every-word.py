class StreamChecker:
    def __init__(self, words):
        self.words = list(words)
        self.stream = ""

    def query(self, letter):
        self.stream += letter
        # Try every word against the end of the whole stream.
        return any(self.stream.endswith(w) for w in self.words)
