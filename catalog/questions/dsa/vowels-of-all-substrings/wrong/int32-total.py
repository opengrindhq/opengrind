def count_vowels(word: str) -> int:
    # Wrong on purpose: the running total is kept in a signed 32-bit integer, so it wraps past 2^31 - 1.
    n = len(word)
    total = 0
    for i, letter in enumerate(word):
        if letter in "aeiou":
            total += (i + 1) * (n - i)
            total = (total + 2**31) % 2**32 - 2**31
    return total
