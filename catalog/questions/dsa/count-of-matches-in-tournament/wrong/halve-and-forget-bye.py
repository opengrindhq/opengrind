def number_of_matches(n: int) -> int:
    # Wrong on purpose: the team that moves on without playing is dropped from the count.
    matches = 0
    while n > 1:
        matches += n // 2
        n = n // 2
    return matches
