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

    reachable = [reach(x) for x in nums]
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if not reachable[i].isdisjoint(reachable[j]):
                count += 1
    return count
