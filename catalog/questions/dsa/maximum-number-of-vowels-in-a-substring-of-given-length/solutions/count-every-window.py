def max_vowels(s: str, k: int) -> int:
    vowels = "aeiou"
    best = 0
    for start in range(len(s) - k + 1):
        count = sum(s[j] in vowels for j in range(start, start + k))  # every letter of this window, from scratch
        best = max(best, count)
    return best
