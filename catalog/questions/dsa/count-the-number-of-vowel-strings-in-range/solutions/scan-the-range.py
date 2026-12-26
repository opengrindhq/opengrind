def vowel_strings(words: list[str], left: int, right: int) -> int:
    vowels = "aeiou"
    count = 0
    for i in range(left, right + 1):
        word = words[i]
        # A one-letter word gives the same letter twice.
        first = word[0]
        last = word[-1]
        if first in vowels and last in vowels:
            count += 1
    return count
