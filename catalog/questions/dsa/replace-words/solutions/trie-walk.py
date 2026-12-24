def replace_words(dictionary, sentence):
    # Each node is a dict of child letters. "$" marks a node where a root ends.
    trie = {}
    for root in dictionary:
        end = trie
        for ch in root:
            is_new = ch not in end
            if is_new:
                end[ch] = {}
            end = end[ch]
        end["$"] = True

    words = sentence.split(" ")
    out = []
    for word in words:
        replacement = word
        node = trie
        for i in range(len(word)):
            child = node.get(word[i])
            if child is None:
                break
            node = child
            if "$" in node:
                replacement = word[:i + 1]
                break
        out.append(replacement)
    return " ".join(out)
