def has_pythagorean_triplet(nums: list[int]) -> bool:
    sq = sorted(x * x for x in nums)
    n = len(sq)
    for k in range(n - 1, 1, -1):
        i, j = 0, k - 1
        while i < j:
            s = sq[i] + sq[j]
            if s == sq[k]:
                return True
            if s < sq[k]:
                i += 1
            else:
                j -= 1
    return False
