def cycle_score(k: int, first: str, second: str) -> list[int]:
    first_wins = second_wins = 0
    for game in range(k):
        x = first[game % len(first)]
        y = second[game % len(second)]
        if x == y:
            continue
        if (x, y) in [('R', 'S'), ('S', 'P'), ('P', 'R')]:
            first_wins += 1
        else:
            second_wins += 1
    return [first_wins, second_wins]
