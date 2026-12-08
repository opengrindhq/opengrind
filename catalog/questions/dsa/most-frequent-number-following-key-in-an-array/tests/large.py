"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# The key is 500 and the followers come from a small pool, so the counts are close.
# The generator retries until the top count belongs to exactly one value.


def contest(rng):
    pool = [1, 2, 3, 999, 1000]
    while True:
        nums = []
        for _ in range(1000):
            if rng.int(1, 4) == 1:
                nums.append(500)
            else:
                nums.append(pool[rng.int(0, 4)])
        counts = {}
        for i in range(999):
            if nums[i] == 500:
                counts[nums[i + 1]] = counts.get(nums[i + 1], 0) + 1
        if not counts:
            continue
        top = max(counts.values())
        if len([v for v in counts if counts[v] == top]) == 1:
            return {"nums": nums, "key": 500}


def alternating(rng):
    # The key and one other value take turns, so every key is followed by the same number.
    return {"nums": [1 if i % 2 == 0 else 7 for i in range(1000)], "key": 1}
