def count_almost_equal_pairs(nums):
    # Wrong on purpose: each number gets at most one swap, so both swaps never land on the same number.
    def near(x):
        s = str(x)
        out = {x}
        for a in range(len(s)):
            for b in range(a + 1, len(s)):
                t = list(s)
                t[a], t[b] = t[b], t[a]
                out.add(int("".join(t)))
        return out

    lists = [near(x) for x in nums]
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if lists[i] & lists[j]:
                count += 1
    return count
