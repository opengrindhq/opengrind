def count_pairs(arr: list[int], k: int) -> int:
    # Wrong on purpose: the partner of remainder 0 is taken as k, which is never in the tally.
    seen = {}
    total = 0
    for x in arr:
        r = x % k
        total += seen.get(k - r, 0)
        seen[r] = seen.get(r, 0) + 1
    return total
