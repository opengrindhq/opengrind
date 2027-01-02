class Encrypter:
    def __init__(self, keys, values, dictionary):
        self.code_of = dict(zip(keys, values))
        self.dictionary = dictionary

    def encrypt(self, word1):
        parts = []
        for ch in word1:
            code = self.code_of.get(ch)
            if code is None:
                return ""
            parts.append(code)
        return "".join(parts)

    def decrypt(self, word2):
        count = 0
        for word in self.dictionary:
            # The code is empty when a letter of the word is not a key, so it never equals word2.
            code = self.encrypt(word)
            if code == word2:
                count += 1
        return count
