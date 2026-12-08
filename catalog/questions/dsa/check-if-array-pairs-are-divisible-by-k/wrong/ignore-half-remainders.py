def can_arrange(arr: list[int], k: int) -> bool:
    # Wrong on purpose: compares each group with its partner group, but a group that is its own partner
    # always matches, so an odd count there slips through.
    count = [0] * k
    for x in arr:
        count[x % k] += 1
    return all(count[r] == count[(k - r) % k] for r in range(k))
