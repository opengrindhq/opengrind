"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    names = ["e" + str(i) for i in range(N)]
    salaries = [rng.int(0, 1_000_000_000) for _ in range(N)]
    return {"names": names, "salaries": salaries}


def top_tie_row(rng):
    # Every employee but one earns the top salary, so the answer is the lone lower earner.
    names = ["e" + str(i) for i in range(N)]
    salaries = [1_000_000_000] * N
    lone = rng.int(0, N - 1)
    salaries[lone] = rng.int(0, 999_999_999)
    return {"names": names, "salaries": salaries}


def rising_row(rng):
    # Salaries rise with position, so the answer sits just before the last employee.
    names = ["e" + str(i) for i in range(N)]
    salaries = [i * 10_000 for i in range(N)]
    return {"names": names, "salaries": salaries}
