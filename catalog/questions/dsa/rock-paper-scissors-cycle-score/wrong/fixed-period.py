def cycle_score(k: int, first: str, second: str) -> list[int]:
    # Wrong on purpose: the cycle is taken as the first string's length alone.
    period = len(first)

    def tally(count: int) -> tuple[int, int]:
        first_wins = second_wins = 0
        for game in range(count):
            x = first[game % len(first)]
            y = second[game % len(second)]
            if x == y:
                continue
            if (x, y) in [('R', 'S'), ('S', 'P'), ('P', 'R')]:
                first_wins += 1
            else:
                second_wins += 1
        return first_wins, second_wins

    full_cycles, leftover = divmod(k, period)
    cycle_first, cycle_second = tally(period)
    left_first, left_second = tally(leftover)
    return [full_cycles * cycle_first + left_first, full_cycles * cycle_second + left_second]
