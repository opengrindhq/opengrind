def max_vowels(s: str, k: int) -> int:
    vowels = "aeiou"
    count = sum(s[j] in vowels for j in range(k))  # the first window, counted once
    best = count
    for i in range(k, len(s)):
        left = i - k  # the letter that drops out of the window
        entering = 1 if s[i] in vowels else 0
        leaving = 1 if s[left] in vowels else 0
        count += entering - leaving
        best = max(best, count)
    return best
