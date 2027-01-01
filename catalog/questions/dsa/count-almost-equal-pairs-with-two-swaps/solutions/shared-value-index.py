def reach(x, width):
    digits = str(x).zfill(width)
    values = {x}
    for a in range(len(digits)):
        for b in range(a + 1, len(digits)):
            swapped = digits[:a] + digits[b] + digits[a + 1:b] + digits[a] + digits[b + 1:]
            values.add(int(swapped))
    return values


def count_almost_equal_pairs(nums):
    width = len(str(max(nums)))
    count = 0
    seen = {}
    holders = {}
    for x in nums:
        reachable = reach(x, width)
        earlier = set()
        for z in reachable:
            earlier.update(holders.get(z, ()))
        found = sum(seen[v] for v in earlier)
        count += found
        seen[x] = seen.get(x, 0) + 1
        for z in reachable:
            holders.setdefault(z, set()).add(x)
    return count
