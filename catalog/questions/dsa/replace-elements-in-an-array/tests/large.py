"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

COUNT = 100_000
LIMIT = 1_000_000


def random_ops(rng):
    # Start from random distinct values, then replace a random value with a random value not present.
    nums = rng.sample(list(range(1, LIMIT + 1)), COUNT)
    present = set(nums)
    values = list(nums)
    operations = []
    for _ in range(COUNT):
        slot = rng.int(0, COUNT - 1)
        old = values[slot]
        while True:
            new = rng.int(1, LIMIT)
            if new not in present:
                break
        present.discard(old)
        present.add(new)
        values[slot] = new
        operations.append([old, new])
    return {"nums": nums, "operations": operations}


def one_slot_chain(rng):
    # The last slot is changed again and again; each new value is one more than the last.
    nums = list(range(1, COUNT + 1))
    operations = [[COUNT + i, COUNT + 1 + i] for i in range(COUNT)]
    return {"nums": nums, "operations": operations}
