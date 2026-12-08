def is_alien_sorted(words: list[str], order: str) -> bool:
    # Wrong on purpose: checks only the first letters of neighbouring words.
    rank = {ch: i for i, ch in enumerate(order)}
    for a, b in zip(words, words[1:]):
        if rank[a[0]] > rank[b[0]]:
            return False
    return True
