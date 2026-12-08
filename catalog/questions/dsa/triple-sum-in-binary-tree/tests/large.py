# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 1000


def random_no_answer(rng):
    # Every value is even and x is odd, so no three nodes can reach x: the search must run to the end.
    return {"root": [2 * rng.int(-500000, 500000) for _ in range(N)], "x": 999999}


def sorted_max(rng):
    # Values climb in steps of 2000 and x is the sum of the three largest, so the answer is found last.
    values = [-1000000 + i * 2000 for i in range(N)]
    return {"root": values, "x": values[-1] + values[-2] + values[-3]}


def deep_chain(rng):
    # The tree is one chain of right children, 1000 levels deep.
    values = [rng.int(-1000000, 1000000) for _ in range(N)]
    tree = [values[0]]
    for v in values[1:]:
        tree.append(None)
        tree.append(v)
    return {"root": tree, "x": rng.int(-3000000, 3000000)}
