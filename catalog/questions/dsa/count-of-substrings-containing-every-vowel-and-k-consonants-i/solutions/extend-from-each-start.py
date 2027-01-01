def count_of_substrings(word: str, k: int) -> int:
    vowels = "aeiou"
    total = 0
    for start in range(len(word)):
        seen = set()
        consonants = 0
        found = 0
        for end in range(start, len(word)):
            ch = word[end]
            if ch in vowels:
                seen.add(ch)
            else:
                consonants += 1
                if consonants > k:
                    break  # every longer substring holds these consonants too
            if consonants == k and len(seen) == 5:
                found += 1
        total += found
    return total
