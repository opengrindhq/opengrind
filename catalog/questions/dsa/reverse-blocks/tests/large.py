"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def big_random(rng):
    # Random values, and block sizes that sometimes run past the end of the list.
    head = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    blocks = [rng.int(1, 5_000) for _ in range(60)]
    return {"head": head, "blocks": blocks}


def big_whole(rng):
    # One block covering the whole list, with the values shuffled.
    head = list(range(N))
    rng.shuffle(head)
    return {"head": head, "blocks": [N]}


def big_small_blocks(rng):
    # Many tiny blocks, so the list is walked in about 40,000 separate blocks.
    head = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    blocks = [rng.int(1, 4) for _ in range(N)]
    return {"head": head, "blocks": blocks}
