def sum_prefix_scores(words):
    root = {}
    # Each node is a dict of child letters, plus a count of the words that pass through it.
    for word in words:
        node = root
        for ch in word:
            child = node.get(ch)
            if child is None:
                child = {"#": 0}
                node[ch] = child
            child["#"] += 1
            node = child

    answer = []
    for word in words:
        node = root
        total = 0
        for ch in word:
            node = node[ch]
            total += node["#"]
        answer.append(total)
    return answer
