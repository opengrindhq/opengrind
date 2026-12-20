class WordDictionary:
    def __init__(self):
        self.root = {}  # each node maps a letter to the node after it

    def add_word(self, word: str) -> None:
        node = self.root
        for letter in word:
            node = node.setdefault(letter, {})
        node["#"] = True  # a stored word ends here

    def search(self, word: str) -> bool:
        # node is where the first i letters of the query lead.
        def match(node: dict, i: int) -> bool:
            if i == len(word):
                return "#" in node  # the query is used up: does a stored word end here?
            letter = word[i]
            if letter == ".":
                for key, child in node.items():  # a dot tries every letter that comes next
                    if key != "#" and match(child, i + 1):
                        return True
                return False
            child = node.get(letter)
            return child is not None and match(child, i + 1)

        return match(self.root, 0)
