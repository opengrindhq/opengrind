# Odd values only, or every value at the limit: no two values add up to a third here, so each answer is false.


def large_odd_random(rng):
    return {"arr": [2 * rng.int(0, 4999) + 1 for _ in range(1000)]}


def large_all_max(rng):
    return {"arr": [10000] * 1000}


def large_distinct_odd(rng):
    odds = [2 * i + 1 for i in range(5000)]
    return {"arr": rng.sample(odds, 1000)}
