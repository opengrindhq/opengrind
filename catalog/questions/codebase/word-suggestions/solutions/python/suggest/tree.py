"""The prefix tree the suggestions come from.

Each node stands for one character, and the path from the root to a node spells a prefix. A node with
a count above 0 ends a word, and the count is how many times that word has been searched.

Every node also keeps its best words: the first MAX_SUGGESTIONS words under it in the box's order,
as (-count, word) keys, so that plain tuple order is the box's order. A suggestion reads them and
nothing else. A count that changes updates the best words of the nodes on its word's path only.

    tree = PrefixTree()
    tree.add("rain", 12)
    tree.add("rainbow", 30)
    tree.best("rai", 5)       # ["rainbow", "rain"]
"""
import bisect

from .ranking import MAX_SUGGESTIONS, Match


class Node:
    __slots__ = ("children", "count", "top")

    def __init__(self):
        self.children = {}  # character -> Node
        self.count = 0
        self.top = []       # the best (-count, word) keys under this node, itself included, best first


class PrefixTree:
    def __init__(self):
        self._root = Node()
        self._words = 0

    def __len__(self):
        """How many words the tree holds."""
        return self._words

    def put(self, word, count):
        """Stores word with count as its count. A count of 0 takes the word out."""
        path = [self._root]
        node = self._root
        for letter in word:
            child = node.children.get(letter)
            if child is None:
                if count == 0:
                    return
                child = node.children[letter] = Node()
            node = child
            path.append(node)
        old = node.count
        if old == count:
            return
        if old == 0:
            self._words += 1
        elif count == 0:
            self._words -= 1
        node.count = count
        old_key, new_key = (-old, word), (-count, word)
        for depth in range(len(word), -1, -1):
            if count > old:
                if not self._raise(path[depth].top, old_key, new_key, old > 0):
                    break
            elif old_key in path[depth].top:
                path[depth].top = self._best_of(path[depth], word[:depth])
            else:
                break  # not among this node's best, so not among any node's above it

    def add(self, word, count):
        """Adds count to word's count; a new word starts with count."""
        self.put(word, self.count(word) + count)

    def remove(self, word):
        """Forgets word and its count. Longer words through the same nodes stay."""
        self.put(word, 0)

    def count(self, word):
        """How many times word has been searched, or 0 for a word the tree doesn't hold."""
        node = self._find(word)
        return 0 if node is None else node.count

    def best(self, prefix, k):
        """The first k words that start with prefix, in the box's order. k is at most MAX_SUGGESTIONS."""
        node = self._find(prefix)
        if node is None:
            return []
        return [word for _, word in node.top[:k]]

    def words_under(self, prefix):
        """Every word that starts with prefix, with its count, in no particular order."""
        start = self._find(prefix)
        if start is None:
            return []
        found = []
        stack = [(start, prefix)]
        while stack:
            node, text = stack.pop()
            if node.count > 0:
                found.append(Match(text, node.count))
            for letter, child in node.children.items():
                stack.append((child, text + letter))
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

    @staticmethod
    def _raise(top, old_key, new_key, was_word):
        """Moves a word whose count went up within one node's best words. False when it isn't among them."""
        if was_word and old_key in top:
            top.remove(old_key)
        elif len(top) == MAX_SUGGESTIONS and new_key >= top[-1]:
            return False
        bisect.insort(top, new_key)
        del top[MAX_SUGGESTIONS:]
        return True

    @staticmethod
    def _best_of(node, text):
        """A node's best words worked out again from its own word and its children's best words."""
        keys = [(-node.count, text)] if node.count > 0 else []
        for child in node.children.values():
            keys.extend(child.top)
        keys.sort()
        return keys[:MAX_SUGGESTIONS]

    def _find(self, prefix):
        """The node prefix leads to, or None when the tree has no such path."""
        node = self._root
        for letter in prefix:
            node = node.children.get(letter)
            if node is None:
                return None
        return node
