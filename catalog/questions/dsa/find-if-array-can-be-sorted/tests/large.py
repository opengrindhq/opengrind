"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    # Random values across the whole range, with the smallest and largest allowed values included.
    return {"nums": [1, 256] + [rng.int(1, 256) for _ in range(N - 2)]}


def sortable_blocks(rng):
    # Sorted values, shuffled inside each run of equal set-bit counts: sortable, but it looks scrambled.
    nums = sorted([1, 256] + [rng.int(1, 256) for _ in range(N - 2)])
    out = []
    run = []
    for x in nums:
        if run and bin(x).count("1") != bin(run[0]).count("1"):
            rng.shuffle(run)
            out.extend(run)
            run = []
        run.append(x)
    rng.shuffle(run)
    out.extend(run)
    return {"nums": out}


def one_swap_off(rng):
    # Sorted values with one neighbouring pair of different set-bit counts swapped: the swap can't be undone.
    nums = sorted([1, 256] + [rng.int(1, 256) for _ in range(N - 2)])
    for i in range(N - 1):
        if bin(nums[i]).count("1") != bin(nums[i + 1]).count("1"):
            nums[i], nums[i + 1] = nums[i + 1], nums[i]
            break
    return {"nums": nums}
