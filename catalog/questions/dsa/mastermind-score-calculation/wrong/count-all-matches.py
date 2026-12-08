def mastermind_score(original: str, guess: str) -> int:
    # Wrong on purpose: exact matches are also counted as shared colours.
    exact = sum(1 for a, b in zip(original, guess) if a == b)
    shared = sum(min(original.count(c), guess.count(c)) for c in "RYGB")
    return 2 * exact + shared
