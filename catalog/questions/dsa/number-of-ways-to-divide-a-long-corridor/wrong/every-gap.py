MOD = 10 ** 9 + 7


def number_of_ways(corridor: str) -> int:
    # Wrong on purpose: counts a divider choice for every gap between seats, including the gaps
    # inside a section.
    seats = 0
    ways = 1
    plants = 0
    for c in corridor:
        if c == "P":
            plants += 1
            continue
        if seats > 0:
            ways = ways * (plants + 1) % MOD
        seats += 1
        plants = 0
    if seats == 0 or seats % 2 == 1:
        return 0
    return ways
