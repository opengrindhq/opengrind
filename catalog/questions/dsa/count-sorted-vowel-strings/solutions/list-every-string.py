def count_vowel_strings(n: int) -> int:
    def extend(length: int, last: int) -> int:
        # How many ways `length` letters that end in vowel `last` can grow to n letters.
        if length == n:
            return 1
        count = 0
        for v in range(last, 5):  # never back to an earlier vowel
            count += extend(length + 1, v)
        return count

    total = 0
    for first in range(5):
        found = extend(1, first)
        total += found
    return total
