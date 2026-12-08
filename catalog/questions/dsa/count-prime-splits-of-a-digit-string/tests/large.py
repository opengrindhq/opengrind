# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 12


def random_digits(rng):
    return {'s': ''.join(str(rng.int(0, 9)) for _ in range(N))}


def odd_digits(rng):
    # Only 3 and 7: every single digit is prime, so at least one split always exists.
    digits = ['3', '7']
    return {'s': ''.join(digits[rng.int(0, 1)] for _ in range(N))}


def zero_heavy(rng):
    # About a third of the digits are 0, so many cut points run into a leading zero.
    return {'s': ''.join('0' if rng.int(0, 2) == 0 else str(rng.int(1, 9)) for _ in range(N))}
