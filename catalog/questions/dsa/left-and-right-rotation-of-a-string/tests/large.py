# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_text(rng):
    # Random lowercase letters at the maximum length, with D anywhere up to the limit.
    text = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {'text': text, 'd': rng.int(1, 100_000)}


def same_letter(rng):
    # Every letter alike, at the largest D: the rotations must both equal the input.
    return {'text': 'z' * N, 'd': 100_000}


def alphabet_cycle(rng):
    # The alphabet repeated to full length, rotated by one less than the length.
    return {'text': ('abcdefghijklmnopqrstuvwxyz' * 3847)[:N], 'd': 99_999}
