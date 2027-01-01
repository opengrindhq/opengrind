def count_of_substrings(word: str, k: int) -> int:
    vowels = "aeiou"
    total = 0
    for start in range(len(word)):
        found = 0
        for end in range(start, len(word)):
            # Read this substring from its first letter.
            seen = len({word[i] for i in range(start, end + 1) if word[i] in vowels})
            consonants = sum(word[i] not in vowels for i in range(start, end + 1))
            if consonants == k and seen == 5:
                found += 1
        total += found
    return total
