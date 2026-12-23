END = "#"  # words are lowercase, so this key can't clash with a letter


def find_all_concatenated_words_in_a_dict(words):
    by_length = sorted(words, key=len)
    trie = {}
    result = []
    for w in by_length:
        n = len(w)
        reach = [False] * (n + 1)  # reach[i]: the first i letters split into words already in the tree
        reach[0] = True
        for start in range(n):
            if not reach[start]:
                continue
            at = trie
            for j in range(start, n):
                child = at.get(w[j])
                if child is None:
                    break
                at = child
                if END in at:
                    reach[j + 1] = True
        if reach[n]:
            result.append(w)
        node = trie
        for ch in w:
            node = node.setdefault(ch, {})
        node[END] = True
    return result
