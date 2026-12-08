def number_of_matches(n: int) -> int:
    # Wrong on purpose: counts the rounds, one per round, instead of the matches played in them.
    rounds = 0
    while n > 1:
        n = n // 2 + n % 2
        rounds += 1
    return rounds
