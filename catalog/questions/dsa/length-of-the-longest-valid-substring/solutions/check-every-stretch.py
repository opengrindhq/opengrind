def longest_valid_substring(word: str, forbidden: list[str]) -> int:
    n = len(word)
    best = 0
    for start in range(n):
        stop = start
        # Once a forbidden string fits, every longer stretch from this start contains it too.
        while stop < n and not any(piece in word[start:stop + 1] for piece in forbidden):
            stop += 1
        length = stop - start
        best = max(best, length)
    return best
