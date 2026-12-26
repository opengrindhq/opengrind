def number_of_matches(n: int) -> int:
    # Wrong on purpose: the team with the bye is forgotten, so only the winners move on.
    matches = 0
    while n > 1:
        played = n // 2
        matches += played
        n = played
    return matches
