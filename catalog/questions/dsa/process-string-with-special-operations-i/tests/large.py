# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_ops(rng):
    # Mostly letters, with stars and percent signs; no hashes, so the result stays at most N characters.
    chars = []
    for _ in range(N):
        r = rng.int(0, 99)
        if r < 90:
            chars.append(chr(97 + rng.int(0, 25)))
        elif r < 97:
            chars.append('*')
        else:
            chars.append('%')
    return {'s': ''.join(chars)}


def letters_then_double(rng):
    # 50,000 letters, then one hash: the result grows to exactly 100,000 characters.
    chars = [chr(97 + rng.int(0, 25)) for _ in range(50000)]
    chars.append('#')
    return {'s': ''.join(chars)}


def reverse_heavy(rng):
    # 50,000 letters, then 50,000 percent signs: many reversals of a long result.
    chars = [chr(97 + rng.int(0, 25)) for _ in range(50000)]
    chars.extend(['%'] * 50000)
    return {'s': ''.join(chars)}
