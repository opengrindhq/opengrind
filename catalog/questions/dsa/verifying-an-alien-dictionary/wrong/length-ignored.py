def is_alien_sorted(words: list[str], order: str) -> bool:
    # Wrong on purpose: when no letter differs, moves on without comparing the lengths.
    position = {ch: i for i, ch in enumerate(order)}
    for a, b in zip(words, words[1:]):
        for x, y in zip(a, b):
            if x != y:
                if position[x] > position[y]:
                    return False
                break
    return True
