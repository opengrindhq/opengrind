# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100000


def random_text(rng):
    chars = []
    for _ in range(N):
        if rng.int(0, 1) == 0:
            chars.append(chr(rng.int(97, 122)))
        else:
            chars.append(chr(rng.int(65, 90)))
    return {'s': ''.join(chars)}


def lower_heavy(rng):
    chars = [chr(rng.int(97, 122)) for _ in range(70000)]
    chars += [chr(rng.int(65, 90)) for _ in range(30000)]
    rng.shuffle(chars)
    return {'s': ''.join(chars)}


def upper_heavy(rng):
    chars = [chr(rng.int(97, 122)) for _ in range(30000)]
    chars += [chr(rng.int(65, 90)) for _ in range(70000)]
    rng.shuffle(chars)
    return {'s': ''.join(chars)}
