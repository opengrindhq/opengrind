N = 100000

# Random lowercase text at the maximum length.
def random_text(rng):
    letters = [chr(97 + rng.int(0, 25)) for _ in range(N)]
    return {'s': ''.join(letters)}

# One letter repeated at the maximum length.
def all_same(rng):
    return {'s': 'a' * N}

# Almost all z, with ten random letters mixed in.
def skewed(rng):
    letters = ['z'] * (N - 10) + [chr(97 + rng.int(0, 24)) for _ in range(10)]
    rng.shuffle(letters)
    return {'s': ''.join(letters)}

# Short random strings over five letters.
def short_random(rng):
    length = rng.int(1, 30)
    letters = [chr(97 + rng.int(0, 4)) for _ in range(length)]
    return {'s': ''.join(letters)}
