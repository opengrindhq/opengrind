def minimum_difference(nums, k):
    best = float("inf")
    ors = []  # distinct ORs of the parts ending at the current number, shortest part first
    for x in nums:
        longer = [x]  # x alone, then every earlier part with x added
        for v in ors:
            longer.append(v | x)
        ors = []
        for w in longer:
            # A longer part only gains bits, so equal values sit side by side.
            if not ors or w != ors[-1]:
                ors.append(w)
        gaps = [abs(k - w) for w in ors]
        best = min(best, min(gaps))
    return best
