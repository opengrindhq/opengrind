def count_balanced_ways(nums1: list[int], nums2: list[int]) -> int:
    MOD = 10**9 + 7
    n = len(nums1)

    def extend(i: int, diff: int) -> int:
        # The good splits that take the choices so far and go on to index i or further.
        if i == n:
            return 0
        good = 0
        for change in (nums1[i], -nums2[i]):
            after = diff + change  # nums1's side less nums2's side
            if after == 0:
                good += 1
            good = (good + extend(i + 1, after)) % MOD
        return good

    total = 0
    for start in range(n):
        found = extend(start, 0)
        tally = total + found
        total = tally % MOD
    return total
