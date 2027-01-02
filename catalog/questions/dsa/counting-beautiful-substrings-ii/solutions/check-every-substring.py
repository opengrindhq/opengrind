def beautiful_substrings(s: str, k: int) -> int:
    count = 0
    for start in range(len(s)):
        vowels = consonants = 0
        for end in range(start, len(s)):
            if s[end] in "aeiou":
                vowels += 1
            else:
                consonants += 1
            product = vowels * consonants
            if vowels == consonants and product % k == 0:
                count += 1
    return count
