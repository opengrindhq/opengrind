class MagicDictionary:
    def __init__(self):
        self.words = []

    def build_dict(self, dictionary):
        self.words = list(dictionary)

    def search(self, search_word):
        for word in self.words:
            if len(word) != len(search_word):
                continue
            differences = 0
            for i in range(len(word)):
                if word[i] != search_word[i]:
                    differences += 1
                    if differences > 1:
                        break
            if differences == 1:
                return True
        return False
