N = 100000


def random_row(rng):
    # One long array of random values, with a random bound.
    return {"arrays": [[rng.int(1, 100000) for _ in range(N)]], "bounds": [rng.int(1, 100000)]}


def multiples_row(rng):
    # Almost every element is a multiple of 720, with one stray value that may be replaced.
    values = [720 * rng.int(1, 138) for _ in range(N - 1)]
    values.append(rng.int(1, 100000))
    rng.shuffle(values)
    return {"arrays": [values], "bounds": [rng.int(1, 100000)]}


def ten_cases(rng):
    # Ten arrays of 10,000 values each, so the total length is 100,000.
    arrays = []
    bounds = []
    for _ in range(10):
        g = rng.int(2, 300)
        values = [g * rng.int(1, 100000 // g) for _ in range(9999)]
        values.append(rng.int(1, 100000))
        rng.shuffle(values)
        arrays.append(values)
        bounds.append(rng.int(1, 100000))
    return {"arrays": arrays, "bounds": bounds}
