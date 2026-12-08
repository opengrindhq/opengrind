def number_of_matches(n: int) -> int:
    matches = 0
    while n > 1:
        matches += n // 2
        # An odd count leaves one team with a bye, so it moves on too.
        n = n // 2 + n % 2
    return matches
