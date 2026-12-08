def count_almost_equal_pairs(nums):
    # Wrong on purpose: only one swap on one of the two numbers is considered.
    count = 0
    for i in range(len(nums)):
        s = str(nums[i])
        near = {nums[i]}
        for a in range(len(s)):
            for b in range(a + 1, len(s)):
                t = list(s)
                t[a], t[b] = t[b], t[a]
                near.add(int("".join(t)))
        for j in range(i + 1, len(nums)):
            if nums[j] in near:
                count += 1
    return count
