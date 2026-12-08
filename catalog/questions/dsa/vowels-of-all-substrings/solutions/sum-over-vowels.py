def count_vowels(word: str) -> int:
    n = len(word)
    total = 0
    for i, letter in enumerate(word):
        if letter in "aeiou":
            # The substrings holding this vowel start at one of i + 1 places and end at one of n - i places.
            total += (i + 1) * (n - i)
    return total
