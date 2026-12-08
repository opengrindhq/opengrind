"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def chain_large(rng):
    # One line of 100,000 servers: every link is critical. Shuffled order, random direction for each link.
    links = []
    for i in range(N - 1):
        links.append([i, i + 1] if rng.int(0, 1) == 0 else [i + 1, i])
    rng.shuffle(links)
    return {"n": N, "connections": links}


def big_cycle(rng):
    # One loop through every server, with the labels shuffled: no link is critical.
    order = list(range(N))
    rng.shuffle(order)
    return {"n": N, "connections": [[order[i], order[(i + 1) % N]] for i in range(N)]}


def random_tree(rng):
    # Each server after the first hangs off a random earlier server: a tree, so every link is critical.
    return {"n": N, "connections": [[rng.int(0, v - 1), v] for v in range(1, N)]}


def mixed_large(rng):
    # A random tree on 98,000 servers plus 2,000 extra links that close loops: 99,999 links, no link repeated.
    n = 98_000
    seen = set()
    links = []
    for v in range(1, n):
        u = rng.int(0, v - 1)
        seen.add((u, v))
        links.append([u, v])
    extra = 0
    while extra < 2000:
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        key = (min(a, b), max(a, b))
        if a == b or key in seen:
            continue
        seen.add(key)
        links.append([a, b])
        extra += 1
    return {"n": n, "connections": links}
