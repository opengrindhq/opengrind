class _Node:
    __slots__ = ('children', 'words')

    def __init__(self):
        self.children = {}
        self.words = []


def spell_checker(dictionary: list[str], query: str) -> list[str]:
    if query in set(dictionary):
        return []
    root = _Node()
    for word in dictionary:
        node = root
        for ch in word:
            child = node.children.get(ch)
            if child is None:
                child = _Node()
                node.children[ch] = child
            node = child
            node.words.append(word)
    node = root
    for ch in query:
        child = node.children.get(ch)
        if child is None:
            break
        node = child
    if node is root:
        return []
    return list(node.words)
