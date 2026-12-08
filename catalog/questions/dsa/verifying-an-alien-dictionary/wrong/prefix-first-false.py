def is_alien_sorted(words: list[str], order: str) -> bool:
    # Wrong on purpose: treats a word that is a prefix of the next one as out of order.
    rank = {ch: i for i, ch in enumerate(order)}
    for a, b in zip(words, words[1:]):
        if a == b:
            continue
        if a.startswith(b) or b.startswith(a):
            return False
        for x, y in zip(a, b):
            if x != y:
                if rank[x] > rank[y]:
                    return False
                break
    return True
