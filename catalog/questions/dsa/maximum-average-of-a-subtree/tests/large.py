# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_tree(rng):
    # Build the tree in level order: each real node gets two child slots, filled or left as null.
    out = [rng.int(-10_000, 10_000)]
    made = 1
    p = 0
    while p < len(out):
        if out[p] is None:
            p += 1
            continue
        for _ in range(2):
            if made < N and rng.int(0, 2) > 0:
                out.append(rng.int(-10_000, 10_000))
                made += 1
            else:
                out.append(None)
        p += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def deep_chain(rng):
    # A right-leaning chain of N nodes, each with a null left child.
    out = []
    for i in range(N):
        out.append(rng.int(-10_000, 10_000))
        if i < N - 1:
            out.append(None)
    return {"root": out}
