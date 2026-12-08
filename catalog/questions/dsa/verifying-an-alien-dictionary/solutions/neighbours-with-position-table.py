def is_alien_sorted(words: list[str], order: str) -> bool:
    position = {ch: i for i, ch in enumerate(order)}
    for a, b in zip(words, words[1:]):
        for x, y in zip(a, b):
            if x != y:
                if position[x] > position[y]:
                    return False
                break
        else:
            # One word is a prefix of the other: the shorter one must come first.
            if len(a) > len(b):
                return False
    return True
