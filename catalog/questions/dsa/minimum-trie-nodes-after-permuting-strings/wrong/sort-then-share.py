def min_trie_nodes(words: list[str]) -> int:
    # Wrong on purpose: sort each word's letters once, then build the trie as given.
    root = {}
    count = 1
    for word in words:
        node = root
        for ch in sorted(word):
            if ch not in node:
                node[ch] = {}
                count += 1
            node = node[ch]
    return count
