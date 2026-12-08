def minimum_difference(nums, k):
    best = float("inf")
    ors = []  # distinct ORs of the parts ending at the current position, shortest part first
    for x in nums:
        new = [x]
        for v in ors:
            # Each longer part's OR is a superset of the shorter one, so equal values sit side by side.
            w = v | x
            if w != new[-1]:
                new.append(w)
        ors = new
        for w in ors:
            best = min(best, abs(k - w))
    return best
