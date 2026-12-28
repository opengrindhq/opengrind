def count_prefix_suffix_pairs(words: list[str]) -> int:
    # A trie whose steps are pairs of letters. "ends" on a node counts the earlier words that stop there.
    root: dict = {}
    total = 0
    for word in words:
        n = len(word)
        node = root
        for k in range(n):
            front, back = word[k], word[n - 1 - k]
            is_new = (front, back) not in node
            if is_new:
                node[(front, back)] = {}
            node = node[(front, back)]
            # Each earlier word that stops here is both the start and the end of this word.
            ends = node.get("ends", 0)
            total += ends
        node["ends"] = node.get("ends", 0) + 1
    return total
