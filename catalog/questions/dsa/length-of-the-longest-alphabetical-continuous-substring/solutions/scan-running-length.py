def longest_continuous_substring(s: str) -> int:
    best = 0
    run = 0
    for i, letter in enumerate(s):
        step = ord(letter) - ord(s[i - 1]) if i > 0 else 0  # the first letter has none before it
        if step == 1:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
