def max_difference(s: str) -> int:
    # Wrong on purpose: a letter that isn't in s has a count of 0, and 0 is taken as an even count.
    counts = [s.count(letter) for letter in "abcdefghijklmnopqrstuvwxyz"]
    return max(c for c in counts if c % 2 == 1) - min(c for c in counts if c % 2 == 0)
