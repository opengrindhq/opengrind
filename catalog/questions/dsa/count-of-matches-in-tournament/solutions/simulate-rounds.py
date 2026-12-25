def number_of_matches(n: int) -> int:
    matches = 0
    while n > 1:
        played = n // 2
        bye = n % 2  # an odd count leaves one team without a partner
        matches += played
        n = played + bye  # the winners move on, and so does the team with the bye
    return matches
