def longest_valid_substring(word: str, forbidden: list[str]) -> int:
    best = 0
    for i in range(len(word)):
        for j in range(i, len(word)):
            # Once a forbidden string fits, every longer stretch from this start contains it too.
            if any(piece in word[i:j + 1] for piece in forbidden):
                break
            best = max(best, j - i + 1)
    return best
