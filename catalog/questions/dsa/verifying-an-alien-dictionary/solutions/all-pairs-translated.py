def is_alien_sorted(words: list[str], order: str) -> bool:
    rank = {ch: i for i, ch in enumerate(order)}
    keys = [tuple(rank[c] for c in w) for w in words]
    return all(keys[i] <= keys[j] for i in range(len(keys)) for j in range(i + 1, len(keys)))
