"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are given in level order, with None for each missing child."""

N = 1000


def complete_tree(rng):
    # Every level is full except the last, which fills from the left, so the list has no gaps.
    return {"root": [rng.int(0, 1000) for _ in range(N)]}


def left_chain(rng):
    # Each node has only a left child, so the columns run from -999 to 0.
    values = [rng.int(0, 1000) for _ in range(N)]
    out = [values[0]]
    for value in values[1:]:
        out.extend([value, None])
    out.pop()
    return {"root": out}


def random_tree(rng):
    # Each present node is followed by its two child slots; each child is present with a fair chance.
    out = [rng.int(0, 1000)]
    queue = [0]
    count = 1
    head = 0
    while head < len(queue):
        for _ in range(2):
            if count < N and rng.int(1, 100) <= 60:
                count += 1
                out.append(rng.int(0, 1000))
                queue.append(len(out) - 1)
            else:
                out.append(None)
        head += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}
