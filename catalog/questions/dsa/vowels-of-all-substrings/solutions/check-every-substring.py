def count_vowels(word: str) -> int:
    total = 0
    for start in range(len(word)):
        vowels_so_far = 0
        for end in range(start, len(word)):
            vowels_so_far += word[end] in "aeiou"
            total += vowels_so_far
    return total
