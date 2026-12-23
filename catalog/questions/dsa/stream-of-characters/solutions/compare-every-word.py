class StreamChecker:
    def __init__(self, words):
        self.words = list(words)
        self.stream = ""

    def query(self, letter):
        self.stream += letter
        # Try every word against the end of the whole stream.
        for i, word in enumerate(self.words):
            if len(word) > len(self.stream):
                continue  # not enough letters have arrived for this word
            start = len(self.stream) - len(word)
            if self.stream.startswith(word, start):
                return True
        return False
