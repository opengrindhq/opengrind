"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LEN = 1000


def small_random(rng):
    # Groups are cut from nums in order, so most cases answer yes; half the time the last group gets a value
    # that nums never has, which answers no.
    nums = [rng.int(0, 3) for _ in range(rng.int(3, 9))]
    groups, pos = [], 0
    while pos < len(nums) and (not groups or rng.int(0, 2) > 0):
        length = rng.int(1, 2)
        if pos + length > len(nums):
            break
        groups.append(nums[pos:pos + length])
        pos += length + rng.int(0, 1)
    if not groups:
        groups.append([nums[0]])
    if rng.int(0, 1):
        groups[-1][0] = 9
    return {"groups": groups, "nums": nums}


def cut_pieces(rng):
    # Every group is a run of nums itself, taken in order, so the answer is yes.
    nums = [rng.int(-9, 9) for _ in range(LEN)]
    groups, pos = [], 0
    while True:
        length = rng.int(1, 6)
        if pos + length > LEN:
            break
        groups.append(nums[pos:pos + length])
        pos += length + rng.int(0, 2)
    return {"groups": groups, "nums": nums}


def piece_missing(rng):
    # The same cut pieces, but the last group holds a value that nums never has.
    nums = [rng.int(-9, 9) for _ in range(LEN)]
    groups, pos = [], 0
    while True:
        length = rng.int(1, 6)
        if pos + length > LEN:
            break
        groups.append(nums[pos:pos + length])
        pos += length + rng.int(0, 2)
    groups[-1][-1] = 10000000
    return {"groups": groups, "nums": nums}


def long_random(rng):
    # Small values and many groups of mixed lengths: the answer is usually no, but not always.
    nums = [rng.int(-2, 2) for _ in range(LEN)]
    groups, total = [], 0
    while total < 900:
        length = rng.int(1, 4)
        if total + length > LEN:
            break
        groups.append([rng.int(-2, 2) for _ in range(length)])
        total += length
    return {"groups": groups, "nums": nums}
