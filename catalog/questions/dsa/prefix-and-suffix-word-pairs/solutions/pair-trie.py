def count_prefix_suffix_pairs(words: list[str]) -> int:
    root: dict = {}
    total = 0
    for word in words:
        n = len(word)
        node = root
        for k in range(n):
            # One step of the walk: the front letter and the back letter together.
            node = node.setdefault((word[k], word[n - 1 - k]), {})
            # The key None counts the earlier words that stop here, so each one is both start and end.
            total += node.get(None, 0)
        node[None] = node.get(None, 0) + 1
    return total
