def string_indices(words_container: list[str], words_query: list[str]) -> list[int]:
    # Each node maps a letter to a child node and keeps the best container word whose path ends there.
    children = [{}]
    best = [-1]

    def offer(node, index):
        # Words arrive in index order, so a tie on length keeps the earlier word.
        if best[node] == -1 or len(words_container[index]) < len(words_container[best[node]]):
            best[node] = index

    for index, word in enumerate(words_container):
        node = 0
        offer(node, index)
        for letter in reversed(word):
            if letter not in children[node]:
                children.append({})
                best.append(-1)
                children[node][letter] = len(children) - 1
            node = children[node][letter]
            offer(node, index)

    answers = []
    for query in words_query:
        node = 0
        for letter in reversed(query):
            if letter not in children[node]:
                break
            node = children[node][letter]
        answers.append(best[node])
    return answers
