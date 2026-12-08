class Encrypter:
    def __init__(self, keys, values, dictionary):
        # Wrong on purpose: a code shared by two keys keeps only the key that comes later.
        self.key_to_code = dict(zip(keys, values))
        self.code_to_key = {v: k for k, v in zip(keys, values)}
        self.dictionary = set(dictionary)

    def encrypt(self, word1):
        parts = []
        for ch in word1:
            if ch not in self.key_to_code:
                return ""
            parts.append(self.key_to_code[ch])
        return "".join(parts)

    def decrypt(self, word2):
        # Decrypts each block to the one key the map remembers, then checks that single result.
        word = [self.code_to_key.get(word2[i:i + 2], "?") for i in range(0, len(word2), 2)]
        return 1 if "".join(word) in self.dictionary else 0
