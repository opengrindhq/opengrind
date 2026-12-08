def beautiful_substrings(s: str, k: int) -> int:
    total = 0
    for start in range(len(s)):
        vowels = consonants = 0
        for end in range(start, len(s)):
            if s[end] in "aeiou":
                vowels += 1
            else:
                consonants += 1
            if vowels == consonants and vowels * consonants % k == 0:
                total += 1
    return total
