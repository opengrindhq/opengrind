def min_trie_nodes(words: list[str]) -> int:
    # Wrong on purpose: sort each word's letters once, then build the trie as given.
    root = {}
    count = 1
    for word in words:
        letters = ''.join(sorted(word))
        node = root
        added = 0
        for ch in letters:
            if ch not in node:
                node[ch] = {}
                added += 1
            node = node[ch]
        count += added
    return count
