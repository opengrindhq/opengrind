def similar_pairs(words: list[str]) -> int:
    # Wrong on purpose: words count as similar only when their sorted letters match, repeats included.
    seen = {}
    pairs = 0
    for word in words:
        key = "".join(sorted(word))
        pairs += seen.get(key, 0)
        seen[key] = seen.get(key, 0) + 1
    return pairs
