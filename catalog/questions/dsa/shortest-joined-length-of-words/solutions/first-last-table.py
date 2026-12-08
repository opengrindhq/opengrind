def minimize_concatenated_length(words: list[str]) -> int:
    INF = float("inf")
    # best[(f, l)]: the shortest joined string that starts with letter f and ends with letter l.
    best = {(words[0][0], words[0][-1]): len(words[0])}
    for word in words[1:]:
        f, l, m = word[0], word[-1], len(word)
        nxt = {}
        for (first, last), cost in best.items():
            # the word goes on the right: the string keeps its own first letter and the word's last letter
            key = (first, l)
            value = cost + m - (last == f)
            if value < nxt.get(key, INF):
                nxt[key] = value
            # the word goes on the left: the string keeps the word's first letter and its own last letter
            key = (f, last)
            value = cost + m - (l == first)
            if value < nxt.get(key, INF):
                nxt[key] = value
        best = nxt
    return min(best.values())
