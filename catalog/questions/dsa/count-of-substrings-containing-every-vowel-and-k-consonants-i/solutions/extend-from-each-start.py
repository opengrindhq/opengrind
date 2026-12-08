def count_of_substrings(word: str, k: int) -> int:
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
                if consonants > k:
                    break
            if consonants == k and len(seen) == 5:
                total += 1
    return total
