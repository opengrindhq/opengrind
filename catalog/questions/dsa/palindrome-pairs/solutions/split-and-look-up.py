def palindrome_pairs(words):
    index = {w: i for i, w in enumerate(words)}
    found = set()
    for i, w in enumerate(words):
        for p in range(len(w) + 1):
            left, right = w[:p], w[p:]
            left_back, right_back = left[::-1], right[::-1]
            after = index.get(left_back) if right == right_back else None
            if after is not None and after != i:
                found.add((i, after))
            before = index.get(right_back) if left == left_back else None
            if before is not None and before != i:
                found.add((before, i))
    return [list(pair) for pair in sorted(found)]
