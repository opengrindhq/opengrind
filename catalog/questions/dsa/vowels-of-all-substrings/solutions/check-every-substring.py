def count_vowels(word: str) -> int:
    total = 0
    for start in range(len(word)):
        vowels = 0  # vowels in word[start..end]
        for end in range(start, len(word)):
            if word[end] in "aeiou":
                vowels += 1
            total += vowels
    return total
