def count_of_substrings(word: str, k: int) -> int:
    vowels = "aeiou"
    total = 0
    for start in range(len(word)):
        found = 0
        for end in range(start, len(word)):
            # Read this substring from its first letter.
            seen = set()
            consonants = 0
            for i in range(start, end + 1):
                if word[i] in vowels:
                    seen.add(word[i])
                else:
                    consonants += 1
            if consonants == k and len(seen) == 5:
                found += 1
        total += found
    return total
