def count_of_substrings(word: str, k: int) -> int:
    # Wrong on purpose: counts substrings with at least k consonants, and never stops early.
    vowels = "aeiou"
    total = 0
    for start in range(len(word)):
        seen = set()
        consonants = 0
        for end in range(start, len(word)):
            ch = word[end]
            if ch in vowels:
                seen.add(ch)
            else:
                consonants += 1
            if consonants >= k and len(seen) == 5:
                total += 1
    return total
