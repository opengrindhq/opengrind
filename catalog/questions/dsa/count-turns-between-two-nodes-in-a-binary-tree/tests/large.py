# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_balanced(rng):
    # Every value once, shuffled, laid out as a complete tree with no gaps.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    source = values[rng.int(0, N - 1)]
    destination = values[rng.int(0, N - 1)]
    return {"root": values, "source": source, "destination": destination}


def deep_zigzag(rng):
    # A chain of 100,000 nodes that alternates left and right, so the path is as deep as possible.
    out = [1]
    for k in range(1, N):
        if k % 2 == 1:
            out += [k + 1, None]
        else:
            out += [None, k + 1]
    while out[-1] is None:
        out.pop()
    return {"root": out, "source": rng.int(1, N), "destination": rng.int(1, N)}
