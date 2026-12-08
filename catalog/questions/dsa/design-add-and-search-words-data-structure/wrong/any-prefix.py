class WordDictionary:
    def __init__(self):
        self.root = {}

    def add_word(self, word: str) -> None:
        node = self.root
        for letter in word:
            node = node.setdefault(letter, {})

    def search(self, word: str) -> bool:
        # Wrong on purpose: no end-of-word mark, so reaching the end of the query always counts.
        def match(node: dict, i: int) -> bool:
            if i == len(word):
                return True
            letter = word[i]
            if letter == ".":
                return any(match(child, i + 1) for child in node.values())
            child = node.get(letter)
            return child is not None and match(child, i + 1)

        return match(self.root, 0)
