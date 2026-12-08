MOD = 10 ** 9 + 7


def number_of_ways(corridor: str) -> int:
    seats = 0
    ways = 1
    plants = 0
    for c in corridor:
        if c == "P":
            plants += 1
            continue
        # An even count of seats so far means the last section is closed, so this seat opens a new one.
        if seats > 0 and seats % 2 == 0:
            ways = ways * (plants + 1) % MOD
        seats += 1
        plants = 0
    if seats == 0 or seats % 2 == 1:
        return 0
    return ways
