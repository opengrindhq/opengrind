def beautiful_substrings(s: str, k: int) -> int:
    # Wrong on purpose: the inner loop stops one letter early, so no substring ends on the last letter.
    n = len(s)
    total = 0
    for start in range(n):
        vowels = 0
        consonants = 0
        for end in range(start, n - 1):
            if s[end] in "aeiou":
                vowels += 1
            else:
                consonants += 1
            if vowels == consonants and vowels * consonants % k == 0:
                total += 1
    return total
