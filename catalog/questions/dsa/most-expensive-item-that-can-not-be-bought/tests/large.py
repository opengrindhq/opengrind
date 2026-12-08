"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def top_pair(rng):
    # The two largest primes under 10,000: the largest possible inputs.
    return {"first": 9967, "second": 9973}


def random_pair(rng):
    # Two distinct primes at most 10,000, found by trial division.
    found = []
    while len(found) < 2:
        c = rng.int(2, 10000)
        if c in found:
            continue
        d = 2
        ok = True
        while d * d <= c:
            if c % d == 0:
                ok = False
                break
            d += 1
        if ok:
            found.append(c)
    return {"first": found[0], "second": found[1]}
