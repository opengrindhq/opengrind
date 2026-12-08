MOD = 10 ** 9 + 7


def number_of_ways(corridor: str) -> int:
    # Wrong on purpose: multiplies by the plants in each gap instead of the places for a divider,
    # so two sections that touch wipe the count out.
    seats = 0
    ways = 1
    plants = 0
    for c in corridor:
        if c == "P":
            plants += 1
            continue
        if seats > 0 and seats % 2 == 0:
            ways = ways * plants % MOD
        seats += 1
        plants = 0
    if seats == 0 or seats % 2 == 1:
        return 0
    return ways
