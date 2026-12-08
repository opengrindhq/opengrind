class Encrypter:
    def __init__(self, keys, values, dictionary):
        self.code_of = dict(zip(keys, values))
        # How many dictionary words encrypt to each code. A word with a letter that is not a key is left out.
        self.counts = {}
        for word in dictionary:
            code = self.encrypt(word)
            if code:
                self.counts[code] = self.counts.get(code, 0) + 1

    def encrypt(self, word1):
        parts = []
        for ch in word1:
            code = self.code_of.get(ch)
            if code is None:
                return ""
            parts.append(code)
        return "".join(parts)

    def decrypt(self, word2):
        return self.counts.get(word2, 0)
