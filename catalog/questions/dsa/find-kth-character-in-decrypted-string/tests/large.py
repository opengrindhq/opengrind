# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_blocks(rng):
    parts = []
    length = 0
    total = 0
    while length < 99_980:
        size = rng.int(1, 6)
        block = ''.join(chr(97 + rng.int(0, 25)) for _ in range(size))
        count = rng.int(1, 999_999_999)
        parts.append(block + str(count))
        length += size + len(str(count))
        total += size * count
    return {'s': ''.join(parts), 'k': rng.int(1, total)}


def one_long_run(rng):
    # One two-letter piece repeated 4 to 5 times 10^14 times: the decrypted length is just under the limit.
    count = rng.int(400_000_000_000_000, 500_000_000_000_000)
    return {'s': 'qw' + str(count), 'k': rng.int(1, 2 * count)}


def split_counts(rng):
    # Many short pieces, often with the same letter in a row, so repeats join up.
    parts = []
    length = 0
    total = 0
    while length < 99_000:
        letter = chr(97 + rng.int(0, 25))
        c = rng.int(1, 9)
        parts.append(letter + str(c))
        length += 2
        total += c
    return {'s': ''.join(parts), 'k': rng.int(1, total)}
