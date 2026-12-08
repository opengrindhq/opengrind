# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
COUNTRIES = ['chad', 'peru', 'oman', 'fr', 'bo', 'new zealand', 'NZ', 'us']


def random_mix(rng):
    countries = [COUNTRIES[rng.int(0, 7)] for _ in range(N)]
    incomes = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"countries": countries, "incomes": incomes}


def one_country(rng):
    # One country with huge incomes: the total overflows 32 bits.
    incomes = [rng.int(999_000_000, 1_000_000_000) for _ in range(N)]
    return {"countries": ["land"] * N, "incomes": incomes}


def many_countries(rng):
    countries = []
    for _ in range(N):
        n = rng.int(0, 49_999)
        countries.append("".join(chr(97 + (n // 26 ** k) % 26) for k in range(4)))
    return {"countries": countries, "incomes": [rng.int(0, 1_000_000_000) for _ in range(N)]}
