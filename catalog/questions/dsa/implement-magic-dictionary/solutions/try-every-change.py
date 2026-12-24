class MagicDictionary:
    def __init__(self):
        self.words = set()

    def build_dict(self, dictionary):
        self.words = set(dictionary)

    def search(self, search_word):
        alphabet = "abcdefghijklmnopqrstuvwxyz"
        for i in range(len(search_word)):
            own = ord(search_word[i]) - ord("a")
            for change in range(26):
                if change == own:
                    continue
                candidate = search_word[:i] + alphabet[change] + search_word[i + 1:]
                if candidate in self.words:
                    return True
        return False
