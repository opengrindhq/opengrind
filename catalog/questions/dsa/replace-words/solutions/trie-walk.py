def replace_words(dictionary, sentence):
    # Each node is a dict of child letters. "$" marks a node where a root ends, and holds that root.
    trie = {}
    for root in dictionary:
        node = trie
        for ch in root:
            is_new = ch not in node
            if is_new:
                node[ch] = {}
            node = node[ch]
        node["$"] = root

    words = sentence.split(" ")
    out = []
    for word in words:
        replacement = word
        node = trie
        for ch in word:
            child = node.get(ch)
            if child is None:
                break
            node = child
            if "$" in node:
                replacement = node["$"]
                break
        out.append(replacement)
    return " ".join(out)
