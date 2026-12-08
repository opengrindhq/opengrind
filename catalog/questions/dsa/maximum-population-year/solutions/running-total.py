def maximum_population(logs: list[list[int]]) -> int:
    start, end = 1950, 2050
    # A birth adds one person from that year on. A death takes one away from the year they die, so they are not counted then.
    change = [0] * (end - start + 2)
    for birth, death in logs:
        change[birth - start] += 1
        change[death - start] -= 1
    best_year, best, alive = start, -1, 0
    for offset in range(end - start + 1):
        alive += change[offset]
        if alive > best:
            best, best_year = alive, start + offset
    return best_year
