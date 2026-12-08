END = "#"


def find_all_concatenated_words_in_a_dict(words):
    trie = {}
    result = []
    for w in sorted(words, key=len):
        n = len(w)
        reach = [False] * (n + 1)  # reach[i]: the letters before position i split into listed words
        reach[0] = True
        for i in range(n):
            if not reach[i]:
                continue
            node = trie
            for j in range(i, n):
                node = node.get(w[j])
                if node is None:
                    break
                if END in node:
                    reach[j + 1] = True
        if reach[n]:
            result.append(w)
        node = trie
        for ch in w:
            node = node.setdefault(ch, {})
        node[END] = True
    return result
