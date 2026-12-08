def count_almost_equal_pairs(nums):
    def reach(x):
        s = str(x)
        out = {x}
        for i in range(len(s)):
            for j in range(i + 1, len(s)):
                t = list(s)
                t[i], t[j] = t[j], t[i]
                out.add(int("".join(t)))
        return out

    count = 0
    seen = {}
    holders = {}
    for x in nums:
        reachable = reach(x)
        earlier = set()
        for z in reachable:
            earlier.update(holders.get(z, ()))
        count += sum(seen[v] for v in earlier)
        seen[x] = seen.get(x, 0) + 1
        for z in reachable:
            holders.setdefault(z, set()).add(x)
    return count
