"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here. Trees are level-order arrays with null
for missing children and trailing nulls trimmed."""


def random_tree(rng):
    # Every node that exists gets a left and a right child about 80% of the time, up to 2,000 nodes.
    out = [rng.int(1, 2000)]
    present = [0]
    count = 1
    head = 0
    while head < len(present):
        for _ in range(2):
            if count < 2000 and rng.int(1, 100) <= 80:
                out.append(rng.int(1, 2000))
                present.append(len(out) - 1)
                count += 1
            else:
                out.append(None)
        head += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out, "k": rng.int(1, 4)}


def chain_tree(rng):
    # Each node has one left child, so the tree is 2,000 levels deep.
    values = [rng.int(1, 2000) for _ in range(2000)]
    out = [values[0]]
    for v in values[1:]:
        out.append(v)
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out, "k": 1}


def full_tree(rng):
    # 1,023 nodes fill every level, so every subtree is perfect and the sizes run from 1 to 1,023.
    return {"root": [rng.int(1, 2000) for _ in range(1023)], "k": 1023}
