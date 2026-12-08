"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_decimal(rng):
    return {'integer_part': str(rng.int(1, 89_999_999)), 'fractional_part': '%08d' % rng.int(0, 99_999_999)}


def heavy_reduce(rng):
    # Fractional digits end in two zeros, so the answer is much smaller than the top number.
    return {'integer_part': str(rng.int(1, 89_999_999)), 'fractional_part': '%08d' % (rng.int(0, 999_999) * 100)}


def prime_tail(rng):
    # Last digit 9 on top: nothing cancels against the power of ten.
    return {'integer_part': str(rng.int(1, 89_999_999)), 'fractional_part': '99999999'}
