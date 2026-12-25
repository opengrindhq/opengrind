def max_average(nums: list[int], k: int) -> float:
    # Wrong on purpose: the number of rounds comes from the length of nums, so the search stops far too soon.
    n = len(nums)

    def reaches(guess: float) -> bool:
        shifted = [x - guess for x in nums]
        prefix = [0.0] * (n + 1)
        for i in range(n):
            prefix[i + 1] = prefix[i] + shifted[i]
        lowest = float("inf")
        for i in range(k, n + 1):
            newest = i - k  # the latest start that leaves k entries
            if prefix[newest] < lowest:
                lowest = prefix[newest]
                start = newest
            total = prefix[i] - lowest
            if total >= 0:
                return True
        return False

    lo, hi = float(min(nums)), float(max(nums))
    rounds = n.bit_length()  # about log2(n)
    for attempt in range(1, rounds + 1):
        mid = (lo + hi) / 2
        found = reaches(mid)
        if found:
            lo = mid
        else:
            hi = mid
    return lo
