"""The prefix tree the suggestions come from.

Each node stands for one character, and the path from the root to a node spells a prefix. A node with
a count above 0 ends a word, and the count is how many times that word has been searched.

    tree = PrefixTree()
    tree.put("rain", 12)
    tree.put("rainbow", 30)
    tree.words_under("rai")   # [Match("rain", 12), Match("rainbow", 30)], in no particular order
"""
from .ranking import Match


class Node:
    __slots__ = ("children", "count")

    def __init__(self):
        self.children = {}  # character -> Node
        self.count = 0


class PrefixTree:
    def __init__(self):
        self._root = Node()
        self._words = 0

    def __len__(self):
        """How many words the tree holds."""
        return self._words

    def put(self, word, count):
        """Stores word with count as its count."""
        node = self._root
        for letter in word:
            child = node.children.get(letter)
            if child is None:
                child = node.children[letter] = Node()
            node = child
        if node.count == 0:
            self._words += 1
        node.count = count

    def count(self, word):
        """How many times word has been searched, or 0 for a word the tree doesn't hold."""
        node = self._find(word)
        return 0 if node is None else node.count

    def remove(self, word):
        """Forgets word and its count. Longer words through the same nodes stay."""
        parent = self._find(word[:-1])
        node = None if parent is None else parent.children.get(word[-1])
        if node is None or node.count == 0:
            return
        del parent.children[word[-1]]
        self._words -= 1

    def words_under(self, prefix):
        """Every word that starts with prefix, with its count, in no particular order."""
        start = self._find(prefix)
        if start is None:
            return []
        found = []
        if start.count > 0:
            found.append(Match(prefix, start.count))
        stack = [(start, prefix)]
        while stack:
            node, text = stack.pop()
            for letter, child in node.children.items():
                word = text + letter
                if child.count > 0:
                    found.append(Match(word, child.count))
                stack.append((child, word))
        return found

    def words(self):
        """Every word in the tree with its count, for the nightly export."""
        return self.words_under("")

    def size(self):
        """Nodes in the tree, the root included. The support console shows it to watch memory."""
        nodes, stack = 0, [self._root]
        while stack:
            node = stack.pop()
            nodes += 1
            stack.extend(node.children.values())
        return nodes

    def _find(self, prefix):
        """The node prefix leads to, or None when the tree has no such path."""
        node = self._root
        for letter in prefix:
            node = node.children.get(letter)
            if node is None:
                return None
        return node
