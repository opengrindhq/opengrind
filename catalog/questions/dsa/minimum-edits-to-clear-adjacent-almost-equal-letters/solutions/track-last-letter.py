def remove_almost_equal_characters(word: str) -> int:
    letters = [ord(ch) - ord("a") for ch in word]
    # best[c]: the fewest changes so far when this position ends up as the letter c.
    best = [0 if c == letters[0] else 1 for c in range(26)]
    for i in range(1, len(word)):
        best = [
            min(best[p] for p in range(26) if abs(p - c) > 1) + (0 if c == letters[i] else 1)
            for c in range(26)
        ]
    return min(best)
