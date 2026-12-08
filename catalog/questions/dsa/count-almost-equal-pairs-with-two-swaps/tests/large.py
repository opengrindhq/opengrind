"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_values(rng):
    return {"nums": [rng.int(1, 9999999) for _ in range(N)]}


def digit_permutations(rng):
    # Every number uses the same seven digits, so many pairs are close but few are equal.
    digits = list("1234567")
    nums = []
    for _ in range(N):
        rng.shuffle(digits)
        nums.append(int("".join(digits)))
    return {"nums": nums}


def swapped_pool(rng):
    # Thirty base values, each number one swap away from a base value: many pairs match in several ways.
    bases = [rng.int(1000000, 9999999) for _ in range(30)]
    nums = []
    for _ in range(N):
        digits = list(str(bases[rng.int(0, 29)]))
        i = rng.int(0, 6)
        j = rng.int(0, 6)
        digits[i], digits[j] = digits[j], digits[i]
        nums.append(int("".join(digits)))
    return {"nums": nums}
