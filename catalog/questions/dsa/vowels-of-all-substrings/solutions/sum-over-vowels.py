def count_vowels(word: str) -> int:
    n = len(word)
    total = 0
    for i, letter in enumerate(word):
        if letter in "aeiou":
            starts = i + 1  # a substring holding this vowel starts at 0..i
            ends = n - i  # and ends at i..n-1
            share = starts * ends
            total += share
    return total
