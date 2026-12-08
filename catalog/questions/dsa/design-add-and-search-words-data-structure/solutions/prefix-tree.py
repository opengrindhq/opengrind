class WordDictionary:
    def __init__(self):
        self.root = {}

    def add_word(self, word: str) -> None:
        node = self.root
        for letter in word:
            node = node.setdefault(letter, {})
        node["#"] = True

    def search(self, word: str) -> bool:
        def match(node: dict, i: int) -> bool:
            if i == len(word):
                return "#" in node
            letter = word[i]
            if letter == ".":
                return any(match(child, i + 1) for key, child in node.items() if key != "#")
            child = node.get(letter)
            return child is not None and match(child, i + 1)

        return match(self.root, 0)
