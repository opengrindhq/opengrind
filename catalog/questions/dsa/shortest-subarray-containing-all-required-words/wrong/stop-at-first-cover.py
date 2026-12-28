def shortest_cover(words: list[str], required: list[str]) -> int:
    # Wrong on purpose: stop at the first run that covers every required word, without shrinking it.
    need = set(required)
    seen = set()
    for right, word in enumerate(words):
        if word in need:
            seen.add(word)
        length = right + 1
        if len(seen) == len(need):
            return length
    return -1
