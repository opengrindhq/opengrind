"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_edges(rng):
    return {"edges": [[f"v{rng.int(0, 4999)}", f"v{rng.int(0, 4999)}"] for _ in range(N)]}


def star_into_hub(rng):
    # Almost every edge ends at one node, so the answer is that node.
    edges = [[f"s{i}", "hub"] for i in range(N - 1)]
    edges.append(["hub", "s0"])
    return {"edges": edges}


def tied_indegrees(rng):
    # 1,000 nodes each with 100 incoming edges: a tie at the top, settled by name.
    targets = [f"n{i % 1000}" for i in range(N)]
    rng.shuffle(targets)
    return {"edges": [[f"s{i}", targets[i]] for i in range(N)]}
