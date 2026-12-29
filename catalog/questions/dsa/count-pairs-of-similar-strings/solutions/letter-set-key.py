def similar_pairs(words: list[str]) -> int:
    seen = {}  # letters -> how many earlier words use exactly those letters
    pairs = 0
    for word in words:
        # Each letter once, in alphabetical order: "pool" gives "lop".
        letters = "".join(sorted(set(word)))
        before = seen.get(letters, 0)
        pairs += before
        seen[letters] = before + 1
    return pairs
