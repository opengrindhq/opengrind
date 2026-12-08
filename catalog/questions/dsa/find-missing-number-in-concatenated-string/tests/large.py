# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def chain_with_gap(rng):
    # Consecutive numbers from a random start, with one value left out near the front.
    value = rng.int(0, 900000)
    gap_at = rng.int(2, 300)
    parts = []
    length = 0
    count = 0
    while True:
        if count == gap_at:
            value += 1
        text = str(value)
        if length + len(text) > 10000:
            break
        parts.append(text)
        length += len(text)
        value += 1
        count += 1
    return {'s': ''.join(parts)}


def all_present(rng):
    # Consecutive numbers from a random start, nothing left out.
    value = rng.int(0, 900000)
    parts = []
    length = 0
    while True:
        text = str(value)
        if length + len(text) > 10000:
            break
        parts.append(text)
        length += len(text)
        value += 1
    return {'s': ''.join(parts)}


def random_digits(rng):
    # Ten thousand random digits: usually no reading at all.
    return {'s': ''.join(str(rng.int(0, 9)) for _ in range(10000))}
