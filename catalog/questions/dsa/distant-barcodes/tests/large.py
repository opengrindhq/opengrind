"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_codes(rng):
    return {"barcodes": [rng.int(1, 10_000) for _ in range(N)]}


def skewed_codes(rng):
    # Half the row is one barcode at the top of the range, the rest are spread out.
    codes = [10_000] * 5_000 + [rng.int(1, 9_999) for _ in range(5_000)]
    rng.shuffle(codes)
    return {"barcodes": codes}


def balanced_codes(rng):
    values = rng.sample(list(range(1, 10_001)), 4)
    codes = [v for v in values for _ in range(2_500)]
    rng.shuffle(codes)
    return {"barcodes": codes}
