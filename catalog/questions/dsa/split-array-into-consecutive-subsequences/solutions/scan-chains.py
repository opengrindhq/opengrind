def is_possible(nums):
    runs = []  # each open run as [last value, length]
    for x in nums:
        best = None
        for run in runs:
            if run[0] == x - 1 and (best is None or run[1] < best[1]):
                best = run
        if best is None:
            runs.append([x, 1])
        else:
            best[0] = x
            best[1] += 1
    return all(length >= 3 for _, length in runs)
