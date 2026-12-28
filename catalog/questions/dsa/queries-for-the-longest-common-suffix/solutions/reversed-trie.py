def string_indices(words_container: list[str], words_query: list[str]) -> list[int]:
    # Each node is a dict: one child node for each letter, and under "best" the index of the
    # best container word whose path passes through it.
    root = {}
    for index, word in enumerate(words_container):
        # Every word passes the root, so the root keeps the shortest word of all.
        if index == 0 or len(word) < len(words_container[root["best"]]):
            root["best"] = index
        node = root
        for letter in reversed(word):
            if letter not in node:
                node[letter] = {}
            node = node[letter]
            held = node.get("best", -1)
            # Words arrive in index order, so a tie on length keeps the earlier word.
            if held == -1 or len(word) < len(words_container[held]):
                node["best"] = index

    answers = []
    for query in words_query:
        deepest = root
        for wanted in reversed(query):
            child = deepest.get(wanted)
            if child is None:
                break
            deepest = child
        chosen = deepest["best"]
        answers.append(chosen)
    return answers
