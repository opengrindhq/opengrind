def longest_continuous_substring(s: str) -> int:
    best = 0
    run = 0
    for i, letter in enumerate(s):
        if i > 0 and ord(letter) - ord(s[i - 1]) == 1:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
