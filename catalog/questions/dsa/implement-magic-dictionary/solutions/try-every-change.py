class MagicDictionary:
    def __init__(self):
        self.words = set()

    def build_dict(self, dictionary):
        self.words = set(dictionary)

    def search(self, search_word):
        for i in range(len(search_word)):
            for letter in "abcdefghijklmnopqrstuvwxyz":
                if letter != search_word[i]:
                    candidate = search_word[:i] + letter + search_word[i + 1:]
                    if candidate in self.words:
                        return True
        return False
