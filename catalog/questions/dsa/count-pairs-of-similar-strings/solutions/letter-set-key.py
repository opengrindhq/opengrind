def similar_pairs(words: list[str]) -> int:
    seen = {}
    pairs = 0
    for word in words:
        key = frozenset(word)
        pairs += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    return pairs
