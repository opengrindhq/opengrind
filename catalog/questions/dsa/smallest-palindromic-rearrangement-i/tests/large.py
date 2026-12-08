# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_palindrome(rng):
    half = [chr(97 + rng.int(0, 25)) for _ in range(N // 2)]
    return {'s': ''.join(half) + ''.join(reversed(half))}


def random_odd_palindrome(rng):
    half = [chr(97 + rng.int(0, 25)) for _ in range(49999)]
    mid = chr(97 + rng.int(0, 25))
    return {'s': ''.join(half) + mid + ''.join(reversed(half))}


def all_z(rng):
    # Every letter the same, so the answer is the input itself.
    return {'s': 'z' * N}
