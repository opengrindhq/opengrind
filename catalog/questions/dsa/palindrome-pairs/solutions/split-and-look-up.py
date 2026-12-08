def palindrome_pairs(words):
    index = {w: i for i, w in enumerate(words)}
    found = set()
    for i, w in enumerate(words):
        for p in range(len(w) + 1):
            left, right = w[:p], w[p:]
            if right == right[::-1]:
                j = index.get(left[::-1])
                if j is not None and j != i:
                    found.add((i, j))
            if left == left[::-1]:
                j = index.get(right[::-1])
                if j is not None and j != i:
                    found.add((j, i))
    return [list(pair) for pair in sorted(found)]
